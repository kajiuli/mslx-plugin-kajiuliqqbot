import QqPage from './views/QqPage.vue';
import './style.css';

// 侧边栏的一级「Kajiuli」统一由 mslx-plugin-kajiulimenu 提供：
// 它会扫描所有 id 以 mslx-plugin-kajiuli 开头的插件入口，把带标题的页面收成二级菜单项。
// 所以这里不再自己声明一级菜单（否则又会出现两个 Kajiuli），只暴露页面本身，
// 并且 hidden=true，免得宿主侧边栏再单独占一行。
export const pluginConfig = {
    name: 'mslx-plugin-kajiuli-qqbot',
    version: '1.6.2',

    routes: [
        {
            path: '/plugin-qq-bot',
            name: 'PluginQqBot',
            component: 'HOST_LAYOUT',
            meta: { title: 'QQ 机器人', icon: 'chat', roleCode: ['admin', 'user'], hidden: true },
            children: [
                {
                    // 真正渲染的页面：占位子路由，不给 title，菜单插件就不会重复收一条
                    path: '',
                    name: 'PluginQqBotPage',
                    component: QqPage,
                    meta: { hidden: true, roleCode: ['admin', 'user'] },
                },
            ],
        },
    ],
};
