# Exact release candidate verification

Verified 9 December 2026 with Unity **2022.3.12f1**. All **1,006 Unity files** under Assets, Packages and ProjectSettings remain byte-identical to the preserved verified private source. No gameplay, art, scene, package or Unity version changes were made.

| Check | Result |
| --- | --- |
| Clean import and C# compilation | Passed in an independent Git clone without Library. Pinned packages restored; manifest and lock unchanged. |
| Scenes | MainMenu, birdland, witchland and Car Race. |
| Dependency audit | 353 runtime dependencies, 0 missing script/prefab/object-reference issues, 0 inspection warnings. |
| Play Mode | Three scene buttons, reset and menu return passed. |
| Focused mechanics | Fruit and bird counters/HUD, spike knockback/deduction, wall-jump action, wheel motor activation and normal chassis movement passed. |
| WebGL | Succeeded; 0 errors, 4 build warnings, 13,270,461 Unity-reported build bytes. |
| Edge browser | Standard browser sandbox, localhost with Brotli response headers; menu, movement/jump, ball spawning, driving, reset and return exercised; captures reviewed. |

Temporary Editor-only helpers were present only in the verification clone. They are absent from this repository. Final documentation updates do not change the verified Unity files. Raw logs, browser profiles and build output remain private.

The historical clipped menu label, Birdland mouse-click null-instantiation error and SpriteShape tessellation warning remain unchanged. This is a scoped verification, not full level traversal or a browser/OS matrix.

Family-art inclusion, relationship-only credit and creator consent/authority are approved. All assets remain included at owner direction; [seven image permissions](ASSET_ACQUISITION.md) are unresolved. The [proposed code licence](../LICENSE-PROPOSED.md) awaits final approval. Successful testing does not resolve third-party rights.

Unity source manifest SHA-256: edf1e8df0e82932ab1023482977707e8b569d6c6c930ef92ce56f870b23b0c10. Computed over sorted UTF-8 path, tab, per-file SHA-256 and newline.
