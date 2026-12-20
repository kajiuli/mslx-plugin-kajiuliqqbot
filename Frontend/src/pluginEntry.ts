import QqPage from './views/QqPage.vue';
import './style.css';

// 侧边栏的一级「Kajiuli」统一由 mslx-plugin-kajiulimenu 提供：
// 它会扫描所有 id 以 mslx-plugin-kajiuli 开头的插件入口，把带标题的页面收成二级菜单项。
// 所以这里不再自己声明一级菜单（否则又会出现两个 Kajiuli），只暴露页面本身，
// 并且 hidden=true，免得宿主侧边栏再单独占一行。
export const pluginConfig = {
    name: 'mslx-plugin-kajiuli-qqbot',
    version: '1.6.3',

    routes: [
        {
            path: '/plugin-qq-bot',
            name: 'PluginQqBot',
            component: 'HOST_LAYOUT',
            meta: { title: 'QQ 机器人', icon: 'chat', roleCode: ['admin', 'user'], hidden: true },
            children: [
                {
                    // 真正渲染的页面。菜单插件（mslx-plugin-kajiulimenu）只会收「有 meta.title 的叶子页」，
                    // 而且是跳过 HOST_LAYOUT 外壳往 children 里找，所以标题必须写在这一层。
                    path: '',
                    name: 'PluginQqBotPage',
                    component: QqPage,
                    meta: { title: 'QQ 机器人', icon: 'chat', roleCode: ['admin', 'user'], hidden: true },
                },
            ],
        },
    ],
};
