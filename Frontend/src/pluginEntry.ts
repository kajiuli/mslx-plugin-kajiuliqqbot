import QqPage from './views/QqPage.vue';
import './style.css';

export const pluginConfig = {
    name: 'mslx-plugin-kajiuli-qqbot',
    version: '1.4.2',

    routes: [
        {
            path: '/plugin-qq-bot',
            name: 'PluginQqBotBase',
            component: 'HOST_LAYOUT',
            meta: { title: 'QQ 机器人', icon: 'chat', roleCode: ['admin', 'user'] },
            children: [
                {
                    path: '',
                    name: 'PluginQqBot',
                    component: QqPage,
                    meta: { title: 'QQ 机器人', hidden: true, roleCode: ['admin', 'user'] },
                },
            ],
        },
    ],
};







