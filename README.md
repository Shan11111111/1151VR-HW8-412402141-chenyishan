# 1151VR-HW8-412402141-陳怡珊

遊戲名稱：兔兔的洞穴冒險
(備註:遊戲中使用的所有圖案均為作者原創手繪繪製，包含角色、背景、圖像素材；遊戲中使用之音樂與音效則出自Pixabay，網址:https://pixabay.com/)

## 1. 專案截圖
<img width="1275" height="760" alt="image" src="https://github.com/user-attachments/assets/8e6aeadb-b73b-4089-b43f-2878c5fc8a23" />

<img width="1280" height="763" alt="image" src="https://github.com/user-attachments/assets/fdb91ee0-e188-4ae0-aac9-bf7cadbaa13b" />


## 2. GitHub 連結
https://github.com/Shan11111111/1151VR-HW8-412402141-chenyishan


## 3. YouTube 連結
https://youtu.be/JIKscTy_uAI


## 4. 製作流程與相關操作

### 4.1 建立 Unity 專案與遊戲場景

- 使用 Unity 6.3 LTS 建立 3D 專案，採用 2D Sprite、正交攝影機與 Physics 2D 系統製作橫向捲軸遊戲，並建立 GameScene 及 ClearScene。
- 匯入自行繪製的兔兔、洞穴背景、雲朵、果實、小蟲、旗幟及過關插圖，將三張不同色調的洞穴背景橫向連接。
- 使用 Box Collider 2D 建立三段地面、兩處陷坑及左右邊界阻隔牆，限制玩家移動範圍並增加跳躍挑戰。

### 4.2 角色控制與走路動畫

- 為玩家加入 Rigidbody 2D 與 Circle Collider 2D，將 Gravity Scale 設為 3，並鎖定 Z 軸旋轉。
- 撰寫 PlayerController.cs，控制左右移動與跳躍，使用 AddForce 施加跳躍力，並依移動方向調整 localScale.x，使角色左右翻轉。
- 使用三張兔兔走路圖片製作 Rabbit_Walk 動畫，透過 Animator Controller 的 IsWalking 參數切換 Rabbit_Idle 與 Rabbit_Walk。

### 4.3 攝影機與雲朵平台

- 撰寫 CameraFollow.cs，讓正交攝影機跟隨角色的 X、Y 座標，並限制攝影機在背景範圍內。
- 雲朵使用 Box Collider 2D、Rigidbody 2D 與 Platform Effector 2D，建立可由下方穿過、從上方站立的單向平台。
- 透過 MovingPlatform.cs 製作水平移動平台，使兔兔站在移動雲朵上時能隨平台移動；透過 TemporaryPlatform.cs 製作踩踏後暫時消失、稍後恢復的雲朵。

### 4.4 敵人、生命值與道具

- 撰寫 EnemyController.cs 及 PlayerHealth.cs，加入小蟲與三點生命值。側面碰撞扣除一點生命，角色閃爍及受到擊退（約 0.2 秒），並具有短暫無敵時間。
- 從上方踩踏小蟲可消滅敵人並使角色反彈；落入陷坑或生命值歸零時，顯示提示並重新開始遊戲。
- 雲朵附近配置果實，透過 Trigger 偵測收集事件，更新果實數量，並使角色移動速度暫時增加 0.1，持續 3 秒。

### 4.5 遊戲介面與場景切換

- 使用 Canvas 與 TextMeshPro 建立開始畫面、遊戲說明、生命值、果實數量與事件提示。
- 在終點旗幟加入 Trigger 碰撞判定，玩家碰觸帶有鑰匙的旗幟後切換至 ClearScene，展示兔兔逃離洞穴、看見蔚藍天空的結局。
- 過關畫面不會自動返回，玩家點擊畫面後才重新進入 GameScene。

### 4.6 背景音樂、音效及行動裝置操作

- 使用 Audio Source 與 AudioManager.cs 管理洞穴背景音樂及開始、跳躍、受傷、踩踏小蟲、收集果實、掉落、死亡等音效；ClearScene 另外播放過關音效與結尾背景音樂。
- 在 Canvas 加入左移、右移及跳躍按鈕，使遊戲同時支援電腦鍵盤與 Android 觸控操作。
- 透過 Build Profiles 設定 Android 橫向遊戲及場景清單，供 APK 匯出使用。（最終 APK 與實機測試結果待確認。）

### 4.7 遊戲操作說明

- 電腦：使用左右方向鍵移動，按 Space 鍵跳躍。
- 手機：使用畫面左下方的左右按鈕移動，右下方的 JUMP 按鈕跳躍。
- 利用雲朵跨越陷坑、收集果實、閃避或踩踏小蟲，最後抵達鑰匙旗幟即可過關。
- 過關後點擊畫面，返回遊戲開始畫面。
