<script setup lang="ts">
import { onMounted, ref } from "vue";
import { createBridgeClient } from "@adofai-web-bridge/client";

type BridgeInfo = {
  modId: string;
  displayName: string;
  mode: string;
  port: number;
};

type GameStatus = {
  scene: string;
  frame: number;
  time: number;
  fps: number;
};

const bridge = createBridgeClient({ autoConnect: false });
const connected = ref(false);
const error = ref("");
const bridgeInfo = ref<BridgeInfo | null>(null);
const gameStatus = ref<GameStatus | null>(null);
const echoText = ref("你好，C#");
const echoResult = ref("");
const events = ref<string[]>([]);

function pushEvent(text: string) {
  events.value = [`${new Date().toLocaleTimeString()} ${text}`, ...events.value].slice(0, 8);
}

async function connect() {
  error.value = "";
  try {
    await bridge.connect();
    connected.value = true;
    pushEvent("已连接到 C# Bridge");
  } catch (err) {
    error.value = err instanceof Error ? err.message : String(err);
  }
}

async function loadBridgeInfo() {
  bridgeInfo.value = await bridge.invoke<BridgeInfo>("bridge.getInfo");
}

async function loadGameStatus() {
  gameStatus.value = await bridge.invoke<GameStatus>("game.getStatus");
}

async function sendEcho() {
  try {
    const result = await bridge.invoke<{ message: string; receivedAt: number }>("demo.echo", {
      message: echoText.value
    });
    echoResult.value = `C# 返回：${result.message}（${new Date(result.receivedAt).toLocaleTimeString()}）`;
  } catch (err) {
    echoResult.value = err instanceof Error ? err.message : String(err);
  }
}

async function askCSharpToEmit() {
  await bridge.invoke("demo.emit");
}

onMounted(() => {
  bridge.listen("bridge.ready", (data) => {
    pushEvent(`bridge.ready ${JSON.stringify(data)}`);
  });

  bridge.listen<{ text: string }>("demo.message", (data) => {
    pushEvent(`C# 事件：${data.text}`);
  });

  void connect();
});
</script>

<template>
  <main class="shell">
    <section class="toolbar">
      <div>
        <h1>ADOFAIWebBridge</h1>
        <p>Vite + Vue + TypeScript 示例前端</p>
      </div>
      <span class="status" :class="{ online: connected }">
        {{ connected ? "已连接" : "未连接" }}
      </span>
    </section>

    <p v-if="error" class="error">{{ error }}</p>

    <section class="actions">
      <button @click="connect">重新连接</button>
      <button @click="loadBridgeInfo">读取 Bridge 信息</button>
      <button @click="loadGameStatus">读取游戏状态</button>
      <button @click="askCSharpToEmit">让 C# 推事件</button>
    </section>

    <section class="grid">
      <article>
        <h2>Bridge 信息</h2>
        <pre>{{ bridgeInfo ?? "尚未读取" }}</pre>
      </article>

      <article>
        <h2>游戏状态</h2>
        <pre>{{ gameStatus ?? "尚未读取" }}</pre>
      </article>
    </section>

    <section class="panel">
      <h2>前端调用 C#</h2>
      <div class="form-row">
        <input v-model="echoText" />
        <button @click="sendEcho">发送 echo</button>
      </div>
      <p class="result">{{ echoResult || "发送后这里会显示 C# 返回值" }}</p>
    </section>

    <section class="panel">
      <h2>C# 事件</h2>
      <ul>
        <li v-for="item in events" :key="item">{{ item }}</li>
      </ul>
    </section>
  </main>
</template>
