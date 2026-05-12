export type BridgeClientOptions = {
  url?: string;
  token?: string;
  autoConnect?: boolean;
};

export type BridgeError = {
  code: string;
  message: string;
};

type RpcResponse<T> = {
  id?: number | string;
  result?: T;
  error?: BridgeError;
};

type BridgeEvent<T = unknown> = {
  event: string;
  data: T;
};

type PendingCall = {
  resolve: (value: unknown) => void;
  reject: (reason?: unknown) => void;
};

export class BridgeClient {
  private socket?: WebSocket;
  private nextId = 1;
  private pending = new Map<number, PendingCall>();
  private listeners = new Map<string, Set<(data: unknown) => void>>();

  constructor(private readonly options: BridgeClientOptions = {}) {
    if (options.autoConnect !== false) {
      void this.connect();
    }
  }

  get connected() {
    return this.socket?.readyState === WebSocket.OPEN;
  }

  connect(): Promise<void> {
    if (this.connected) {
      return Promise.resolve();
    }

    const socket = new WebSocket(this.resolveUrl());
    this.socket = socket;

    return new Promise((resolve, reject) => {
      socket.onopen = () => resolve();
      socket.onerror = () => reject(new Error("ADOFAIWebBridge connection failed."));
      socket.onmessage = (event) => this.handleMessage(event.data);
      socket.onclose = () => {
        for (const call of this.pending.values()) {
          call.reject(new Error("ADOFAIWebBridge connection closed."));
        }
        this.pending.clear();
      };
    });
  }

  disconnect() {
    this.socket?.close();
    this.socket = undefined;
  }

  async invoke<T>(method: string, params?: unknown): Promise<T> {
    await this.connect();

    if (!this.socket || this.socket.readyState !== WebSocket.OPEN) {
      throw new Error("ADOFAIWebBridge is not connected.");
    }

    const id = this.nextId++;
    const payload = JSON.stringify({ id, method, params });
    this.socket.send(payload);

    return new Promise<T>((resolve, reject) => {
      this.pending.set(id, {
        resolve: resolve as (value: unknown) => void,
        reject
      });
    });
  }

  listen<T>(eventName: string, callback: (data: T) => void): () => void {
    let set = this.listeners.get(eventName);
    if (!set) {
      set = new Set();
      this.listeners.set(eventName, set);
    }

    const wrapped = callback as (data: unknown) => void;
    set.add(wrapped);

    return () => {
      set?.delete(wrapped);
    };
  }

  private handleMessage(raw: string) {
    const message = JSON.parse(raw) as RpcResponse<unknown> | BridgeEvent;

    if ("event" in message) {
      this.listeners.get(message.event)?.forEach((listener) => listener(message.data));
      return;
    }

    if (message.id == null) {
      return;
    }

    const pendingId = typeof message.id === "number" ? message.id : Number(message.id);
    const pending = this.pending.get(pendingId);
    if (!pending) {
      return;
    }

    this.pending.delete(pendingId);
    if (message.error) {
      pending.reject(new Error(`${message.error.code}: ${message.error.message}`));
      return;
    }

    pending.resolve(message.result);
  }

  private resolveUrl() {
    const explicitUrl = this.options.url;
    if (explicitUrl) {
      return appendToken(explicitUrl, this.resolveToken());
    }

    const protocol = location.protocol === "https:" ? "wss:" : "ws:";
    return appendToken(`${protocol}//${location.host}/rpc`, this.resolveToken());
  }

  private resolveToken() {
    return (
      this.options.token ||
      new URLSearchParams(location.search).get("bridgeToken") ||
      (import.meta as unknown as { env?: Record<string, string> }).env?.VITE_BRIDGE_TOKEN ||
      ""
    );
  }
}

export function createBridgeClient(options?: BridgeClientOptions) {
  return new BridgeClient(options);
}

function appendToken(url: string, token: string) {
  if (!token) {
    return url;
  }

  const separator = url.includes("?") ? "&" : "?";
  return `${url}${separator}token=${encodeURIComponent(token)}`;
}
