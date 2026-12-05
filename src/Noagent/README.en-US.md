# Noagent Anti-proxy plugin

- author: Jonesn，肝帝熙恩
- source: TShock Chinese official group
- Calls `https://blackbox.ipinfo.app/lookup/` by default, and the actual measurement effect is OK; set `Provider` to use [VPNDetection](https://vpndetection.io) instead, which blocks VPN and Tor addresses. Its VPN flag takes a free key in `VPNDetectionKey` ([terms](https://vpndetection.io/terms), [privacy](https://vpndetection.io/privacy)); an answer without the flag is logged as an error, never passed as clean

## Instruction

```
none
```

## Configuration
> Configuration file location: tshock/Noagent.en-US.json
```json5
{
  "Provider": "blackbox", // blackbox or vpndetection
  "VPNDetectionKey": "" // VPNDetection's API key, free at vpndetection.io, for the VPN flag
}
```

## Feedback
- Github Issue -> TShockPlugin Repo: https://github.com/UnrealMultiple/TShockPlugin
- TShock QQ Group: 816771079
- China Terraria Forum: trhub.cn, bbstr.net, tr.monika.love
