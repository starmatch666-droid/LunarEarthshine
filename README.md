# Lunar Earthshine / 月夜补光

[Download v0.1.0 · 下载插件](https://github.com/starmatch666-droid/LunarEarthshine/releases/download/v0.1.0/LunarEarthshine-0.1.0.zip) · [简体中文](#简体中文)

## English

Keep rover wheels, ladders and terrain visible during the long lunar night in Kerbal Space Program with Real Solar System. Press **F8** in external flight view near the Moon to adjust the light or turn it off. The controls are in Simplified Chinese.

| Mode | Effect |
| --- | --- |
| Work light · 作业补光 | Keeps a minimum level of light even when Earth is below the horizon. Enabled by default. |
| Earthshine · 地球反照 | Follows the phase and elevation of Earth. Fades out as Earth sets. |

**Install** by merging the ZIP's GameData folder into your KSP directory. Check for `GameData/LunarEarthshine/LunarEarthshine.dll`. The GitHub source archives contain only the source. Tested on KSP 1.12.5 with RSS, Deferred and PlanetShine. The plugin targets the RSS Moon. It does not target the stock Mun.

The light fades in between sunset and 6° below the horizon, then fades out between 5 and 20 km above the surface. This visual approximation uses a shadowless light and ignores local terrain occlusion and eclipses. It leaves solar power and orbital mechanics unchanged.

## 简体中文

为 KSP 真实太阳系（RSS）的月夜作业提供冷色补光，让你在静海驾驶月球车、部署设备时能看清地形和舱体。已在 KSP 1.12.5、RSS、Deferred 和 PlanetShine 共存的环境中试用。仅针对 RSS 月球，原版 Mun 不生效。

1. 下载页面顶部的安装包，将压缩包里的 GameData 合并到 KSP 根目录。GitHub 自动生成的源码包不含 DLL。
2. 在月球附近切换到飞行外部视角，按 **F8** 打开中文面板。拖动滑块调亮度，点「补光已开」可关闭照明。关闭面板会保留当前效果。
3. 「作业补光」在地球落下后保留基础亮度。「地球反照」按地球相位和仰角调光，地球落下后关闭。

太阳高度从 0° 降至 −6° 时补光逐渐增强，离地 5 至 20 km 逐渐淡出。补光不投射额外阴影，不模拟山体遮挡和月食，不改变太阳能发电和轨道物理。

## Settings and removal / 设置与卸载

Settings / 设置文件 · `GameData/LunarEarthshine/PluginData/settings.cfg`

Exit KSP and remove the LunarEarthshine folder to uninstall. 退出游戏后移走 GameData 内的 LunarEarthshine 文件夹即可卸载。

## Build / 编译

Windows PowerShell with a local KSP installation / 使用本机 KSP 程序集编译

```powershell
.\Source\build.ps1 -Game 'D:\Games\Kerbal Space Program'
```

## Download verification / 下载校验

| File / 文件 | SHA-256 |
| --- | --- |
| [LunarEarthshine-0.1.0.zip](https://github.com/starmatch666-droid/LunarEarthshine/releases/download/v0.1.0/LunarEarthshine-0.1.0.zip) | `CDC7D104C9230A6BB8825074B33AAF9E427E624959B17C7D8829332E09816FC3` |

## License / 许可

[STARM-NC-1.0](LICENSE)

Only original code, configuration and documentation by starmatch666-droid are covered. Third-party material, including upstream text, assets and dependencies, remains subject to its original terms.

仅适用于本项目作者的原创代码、配置和文档。第三方内容沿用原许可。

### Noncommercial use / 非商业使用

[STARM-NC-1.0](LICENSE) applies only to the author’s original contributions. Free sharing and modifications require attribution. Free public videos and streams may earn platform ad revenue. Other commercial use requires written permission. Anthropic is excluded. Third-party terms remain in effect.

仅限作者原创部分。允许署名后免费转载和修改，免费公开的实况、展示、评测和教程可获得平台广告分成。其他商用须另获书面许可。禁止 Anthropic 使用。第三方内容沿用原授权。
