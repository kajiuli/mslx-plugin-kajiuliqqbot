import { createApp } from 'vue';
import QqPage from '../src/views/QqPage.vue';
import '../src/style.css';

// 本地预览：把插件接口的返回假造出来，只看样式和排版
const now = Date.now();
const fake: Record<string, any> = {
  '/status': {
    qq: { status: 'online', selfName: 'KajiuliBot', appId: '102000001', error: '', intents: (1 << 25) | (1 << 30) },
    stats: { msgsIn: 128, msgsOut: 96, cmds: 17, cmdFail: 1, bindings: 6 },
    servers: [
      { instanceId: 2, name: 'Banner 1.20.1', running: true },
      { instanceId: 3, name: 'Immersive', running: false },
    ],
    dataPath: 'D:\\MSLX\\MSLXData\\DaemonData\\PluginsData\\mslx-plugin-kajiuli-qqbot\\data',
  },
  '/config': {
    config: {
      qq: {
        appId: '102000001',
        appSecret: 'abcd****wxyz',
        ownerOpenIds: ['8A3F1C2B4D5E'],
        intents: (1 << 25) | (1 << 30),
        customCommands: [
          { name: '白天', cmd: 'time set day' },
          { name: '清怪', cmd: 'kill @e[type=!player]' },
        ],
        customOwnerOnly: true,
        showServerTag: true,
        auth: { apiRoot: '', registerUrl: '' },
      },
      servers: [
        {
          instanceId: 2, name: 'Banner 1.20.1',
          groupOpenId: 'C9A5F3D2E1B74A6C8D0E',
          channelId: '',
          syncCode: 'x7k2-9f1',
          chatBridge: true, allowCmd: true, offlineMinutes: 10, restartWindow: 300,
          events: { open: true, close: true, restart: false, offline: true, recover: false, join: false, quit: false, death: false, count: true },
        },
      ],
    },
  },
  '/instances': [
    { id: 2, name: 'Banner 1.20.1', running: true },
    { id: 3, name: 'Immersive', running: false },
  ],
  '/recent': [
    { kind: 'group', id: 'C9A5F3D2E1B74A6C8D0E', name: '服务器一群', at: now - 60_000, hits: 23 },
    { kind: 'c2c', id: 'E7B21D8C4A9F3056', name: '', at: now - 900_000, hits: 4 },
    { kind: 'guild', id: '5678901234', name: 'guild:445566', at: now - 3_600_000, hits: 2 },
  ],
  '/logs': [
    { seq: 1, clock: '19:02:11', level: 'info', message: 'Kajiuli QQ 机器人插件载入，数据目录：D:\\MSLX\\...' },
    { seq: 2, clock: '19:02:12', level: 'info', message: '已配置实例 1 个，事件位 1073741824' },
    { seq: 3, clock: '19:02:13', level: 'info', message: 'QQ 网关已发送鉴权（intents=1073741856）' },
    { seq: 4, clock: '19:02:14', level: 'info', message: 'QQ 机器人已上线：KajiuliBot（102000001）' },
    { seq: 5, clock: '19:03:40', level: 'warn', message: '群播报失败：code=40034 no permission。群主动消息每月只有 4 条额度' },
    { seq: 6, clock: '19:04:02', level: 'info', message: 'QQ 执行：Banner 1.20.1 ← time set day' },
  ],
};

const realFetch = window.fetch.bind(window);
window.fetch = async (input: any, init?: any) => {
  const url = typeof input === 'string' ? input : input.url;
  const key = Object.keys(fake).find((k) => String(url).includes(k));
  if (key) {
    return new Response(JSON.stringify({ code: 200, message: 'ok', data: fake[key] }), {
      status: 200,
      headers: { 'Content-Type': 'application/json' },
    });
  }
  return realFetch(input, init);
};

createApp(QqPage).mount('#app');
