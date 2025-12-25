# 坦克大決戰 - Battle City

## 遊戲簡介

這是一款經典的坦克對戰遊戲，玩家需要操控坦克消滅敵軍並保衛基地。遊戲採用 Windows Forms 開發，使用 GDI+ 進行圖形繪製，提供流暢的遊戲體驗。

## 遊戲操作

### 基本按鍵

| 按鍵 | 功能 |
|------|------|
| ↑ / W | 向上移動 |
| ↓ / S | 向下移動 |
| ← / A | 向左移動 |
| → / D | 向右移動 |
| 空白鍵 | 發射子彈 |
| P | 暫停/繼續遊戲 |
| ENTER | 開始遊戲/重新開始 |

### 遊戲畫面

![Img Main Screen](WindowsTankGame/img_main_screen.png)

遊戲主要分為兩個區域：

#### 1. 遊戲區域 (左側)
- **尺寸**: 26×26 格 (416×416 像素)
- **每格大小**: 16×16 像素
- **玩家坦克**: 金黃色坦克 (32×32 像素)
- **敵方坦克**: 不同顏色代表不同類型
- **基地**: 位於地圖下方中央，顯示為老鷹圖案
- **障礙物**: 磚牆、鋼牆、水域、草叢等

#### 2. HUD 區域 (右側)
- **關卡資訊**: 當前關卡編號
- **分數**: 累計得分
- **生命**: 剩餘生命數量（最多顯示 3 個）
- **敵軍數量**: 剩餘敵軍數量圖示（最多顯示 20 個）

## 遊戲元素

### 地形種類

| 地形 | 外觀 | 特性 |
|------|------|------|
| **空地** | 黑色區域 | 可自由通行 |
| **磚牆** | 褐色磚塊 | 可被子彈摧毀，阻擋移動 |
| **鋼牆** | 銀灰色金屬 | 普通子彈無法摧毀，升級子彈可破壞 |
| **水域** | 藍色波紋 | 無法通行，子彈可穿越 |
| **草叢** | 綠色植物 | 可通行，視覺上遮蔽坦克 |
| **冰面** | 淺藍色冰塊 | 可通行，移動時打滑（目前未實作打滑效果）|
| **基地** | 金色老鷹 | 需保護的目標，被摧毀即遊戲結束 |

### 坦克種類

#### 玩家坦克
- **顏色**: 金黃色
- **速度**: 2.5 像素/幀（可透過道具提升）
- **生命**: 初始 3 條
- **射速**: 20 幀冷卻時間
- **特殊能力**: 可透過道具升級火力和速度

#### 敵方坦克

| 類型 | 顏色 | 速度 | 血量 | 射速 | 分數 |
|------|------|------|------|------|------|
| **基本型** (Basic) | 灰色 | 1.5 | 1 | 普通 | 100 |
| **快速型** (Fast) | 淺藍色 | 3.0 | 1 | 普通 | 200 |
| **火力型** (Power) | 紅色 | 2.0 | 1 | 快速 | 300 |
| **裝甲型** (Armor) | 綠色 | 1.0 | 4 | 普通 | 400 |

**敵軍生成機制**:
- 每關最多 20 個敵軍
- 同時最多 4 個敵軍在場
- 生成間隔: 120 幀（約 2 秒）
- 生成點: 地圖上方三個位置（左、中、右）
- 敵軍類型機率:
  - 基本型: 40%
  - 快速型: 20%
  - 火力型: 20%
  - 裝甲型: 20%

### 道具系統

道具會在消滅敵軍時有 15% 機率掉落，效果如下：

| 道具 | 圖示 | 效果 |
|------|------|------|
| **星星** (Star) | ★ | 升級坦克等級，提升速度和火力 |
| **坦克** (Tank) | T | 增加 1 條生命 |
| **護盾** (Shield) | S | 獲得 5 秒無敵時間 |
| **炸彈** (Bomb) | B | 消滅場上所有敵軍 |
| **時鐘** (Clock) | C | 凍結敵軍 5 秒 |
| **鏟子** (Shovel) | W | 將基地周圍磚牆升級為鋼牆 |

**道具特效**:
- 閃爍動畫（每 10 幀切換顯示/隱藏）
- 自動消失（拾取後）
- 拾取判定: 坦克碰撞到道具範圍

### 子彈系統

- **玩家子彈**: 黃色圓形
- **敵軍子彈**: 白色圓形
- **子彈尺寸**: 8×8 像素
- **基本速度**: 8 像素/幀
- **升級效果**:
  - 等級 1: 普通威力，速度 8
  - 等級 2: 可摧毀鋼牆，速度 10
  - 等級 3: 可摧毀鋼牆，速度 12
- **子彈碰撞**: 玩家子彈與敵軍子彈相撞會同時消失

### 爆炸效果

- **大型爆炸**: 坦克被摧毀時（32 像素）
- **小型爆炸**: 子彈擊中障礙物時（16 像素或 12 像素）
- **動畫幀數**: 15 幀
- **視覺效果**: 三層漸變（外層橙色、中層黃色、核心白色）
- **透明度**: 隨時間遞減

## 關卡系統

### 關卡循環

遊戲共有 3 種關卡佈局，循環重複：
- **關卡 1, 4, 7...**: 佈局 1（分散磚牆）
- **關卡 2, 5, 8...**: 佈局 2（縱向牆壁）
- **關卡 3, 6, 9...**: 佈局 3（隨機混合）

### 關卡佈局詳情

#### 佈局 1: 分散磚牆
- 磚牆分佈: 以 4×4 格間距均勻分布 2×2 磚牆塊
- 鋼牆: 左右各一個 2×2 鋼牆塊（位於中央高度）
- 水域: 中央 2×4 水域

#### 佈局 2: 縱向牆壁
- 磚牆: 多組縱向 2×4 磚牆，間隔 6 格
- 草叢: 兩片 4×4 草叢區域
- 鋼牆: 左右邊界各 2×2 鋼牆

#### 佈局 3: 隨機混合
- 隨機分布的磚牆和鋼牆
- 左右各一片水域
- 底部冰面區域

### 基地保護

- 基地為 2×2 格（32×32 像素）
- 基地周圍預設有磚牆保護
- 使用鏟子道具可將磚牆升級為鋼牆
- 基地被任何子彈擊中即遊戲結束

### 過關條件

- 消滅所有 20 個敵軍
- 基地未被摧毀
- 過關後有 2 秒延遲，然後自動進入下一關

### 遊戲結束條件

- 玩家生命耗盡
- 基地被摧毀

## 遊戲狀態

| 狀態 | 說明 |
|------|------|
| **Title** | 標題畫面，按 ENTER 開始遊戲 |
| **Playing** | 遊戲進行中 |
| **Paused** | 暫停狀態 |
| **GameOver** | 遊戲結束，顯示最終分數和關卡 |
| **LevelComplete** | 關卡完成（過渡狀態）|

---

## 開發者技術文檔

### 技術架構

#### 開發環境
- **框架**: .NET Framework 4.8.1
- **語言**: C# 7.3
- **UI 框架**: Windows Forms
- **圖形 API**: GDI+ (System.Drawing)

#### 專案結構

```
WindowsTankGame/
├── Program.cs              # 程式進入點
├── Form1.cs               # 主表單與遊戲循環
├── GameEngine.cs          # 遊戲邏輯核心
├── GameMap.cs             # 地圖系統
├── Tank.cs                # 坦克基類與子類
├── Bullet.cs              # 子彈系統
├── TileType.cs            # 地形類型枚舉
├── Direction.cs           # 方向枚舉
└── Form1.Designer.cs      # 表單設計器代碼
```

### 核心技術實現

#### 1. 雙緩衝繪圖技術

**實現方式**: BufferedGraphics

```csharp
// 初始化雙緩衝
context = BufferedGraphicsManager.Current;
context.MaximumBuffer = new Size(ClientSize.Width + 1, ClientSize.Height + 1);
buffer = context.Allocate(CreateGraphics(), ClientRectangle);

// 繪製循環
buffer.Graphics.Clear(Color.Black);
gameEngine.Draw(buffer.Graphics);  // 繪製到緩衝區
buffer.Render();                   // 渲染到螢幕
```

**優點**:
- 消除閃爍 (Flickering)
- 提升繪圖效能
- 平滑的視覺效果

**關鍵設置**:
```csharp
this.SetStyle(ControlStyles.AllPaintingInWmPaint | 
              ControlStyles.UserPaint | 
              ControlStyles.OptimizedDoubleBuffer, true);
```

#### 2. 遊戲循環 (Game Loop)

**幀率**: 約 60 FPS (16ms/幀)

```csharp
gameTimer = new Timer();
gameTimer.Interval = 16;  // 1000ms / 60 ≈ 16ms
gameTimer.Tick += GameTimer_Tick;
```

**每幀處理流程**:
1. 處理持續按鍵輸入 (`HandleMovement()`)
2. 更新遊戲邏輯 (`gameEngine.Update()`)
3. 觸發重繪 (`this.Invalidate()`)
4. 雙緩衝繪製 (`Form1_Paint()`)

#### 3. GDI+ 繪圖技術

##### 圖形基本繪製

**坦克繪製** - 組合圖形:
```csharp
// 履帶 (深色矩形)
g.FillRectangle(trackBrush, X, Y, 8, Size);

// 車身 (主色矩形)
g.FillRectangle(bodyBrush, X + 6, Y + 6, Size - 12, Size - 12);

// 砲塔 (圓形)
g.FillEllipse(turretBrush, X + 8, Y + 8, Size - 16, Size - 16);

// 砲管 (方向性矩形)
g.FillRectangle(barrelBrush, X + Size/2 - 2, Y, 4, Size/2);
```

**地形繪製** - Tile-Based:
- 每個 Tile 16×16 像素
- 使用 `FillRectangle`, `FillEllipse`, `DrawLine` 組合
- 磚牆: 填充 + 網格線條
- 鋼牆: 多層矩形疊加（明暗效果）
- 水域: 藍色底 + 波紋線條

**爆炸特效** - 多層透明圓形:
```csharp
float progress = (float)Frame / MaxFrames;
int alpha = (int)(255 * (1 - progress));  // 漸隱
int currentSize = (int)(Size * (1 + progress * 0.5f));  // 擴大

// 外層、中層、核心三層繪製
```

##### 透明度與顏色處理

```csharp
// ARGB 顏色系統
Color.FromArgb(alpha, red, green, blue);

// 護盾閃爍效果
int alpha = (int)(100 + 50 * Math.Sin(ShieldTimer * 0.3));
```

##### 文字渲染

```csharp
using (Font font = new Font("Arial", 12, FontStyle.Bold))
using (Brush brush = new SolidBrush(Color.White))
{
    g.DrawString(text, font, brush, x, y);
}
```

#### 4. 碰撞檢測系統

##### 像素級碰撞

```csharp
public Rectangle GetBounds()
{
    return new Rectangle((int)X, (int)Y, Size, Size);
}

if (rect1.IntersectsWith(rect2))
{
    // 碰撞處理
}
```

##### Tile-Based 碰撞

```csharp
int startX = bounds.X / TileSize;
int startY = bounds.Y / TileSize;
int endX = (bounds.X + bounds.Width - 1) / TileSize;
int endY = (bounds.Y + bounds.Height - 1) / TileSize;

// 檢查範圍內所有 Tile
for (int x = startX; x <= endX; x++)
{
    for (int y = startY; y <= endY; y++)
    {
        if (IsBlocking(GetTile(x, y)))
            return true;
    }
}
```

**優化策略**:
- 僅檢測物體邊界覆蓋的 Tile
- 提前返回，減少不必要的檢測

#### 5. 敵軍 AI 系統

##### 隨機行為算法

**移動邏輯**:
```csharp
private int moveTimer;
private int directionChangeInterval;

// 每隔隨機時間改變方向
if (moveTimer >= directionChangeInterval)
{
    directionChangeInterval = random.Next(30, 90);  // 0.5-1.5秒
    
    // 40% 機率追蹤玩家
    if (random.NextDouble() < 0.4)
    {
        // 計算玩家方向
        float dx = player.X - X;
        float dy = player.Y - Y;
        
        // 選擇較大差距的方向
        if (Math.Abs(dx) > Math.Abs(dy))
            Direction = dx > 0 ? Right : Left;
        else
            Direction = dy > 0 ? Down : Up;
    }
    else
    {
        // 60% 機率隨機方向
        Direction = (Direction)random.Next(4);
    }
}
```

**射擊邏輯**:
```csharp
// 每幀有 2% 機率射擊
if (enemy.CanShoot() && random.NextDouble() < 0.02)
{
    Bullet bullet = enemy.Shoot(false);
}
```

##### Random 初始化策略

**問題**: 多個敵軍同時創建會得到相同隨機數

**解決方案**: 使用 GUID 種子
```csharp
random = new Random(Guid.NewGuid().GetHashCode());
```

#### 6. 敵軍生成管理

##### 生成頻率控制

```csharp
public int SpawnTimer { get; set; }
public int MaxEnemiesOnScreen { get; set; } = 4;

private void SpawnEnemies()
{
    if (EnemiesRemaining <= 0) return;
    
    // 計算當前存活敵軍
    int aliveCount = Enemies.Count(e => e.IsAlive);
    
    SpawnTimer++;
    
    if (aliveCount < MaxEnemiesOnScreen && SpawnTimer >= 120)
    {
        SpawnTimer = 0;
        SpawnEnemy();
    }
}
```

##### 生成點檢測

```csharp
private Point[] spawnPoints = new Point[]
{
    new Point(0, 0),                          // 左上
    new Point(12 * TileSize, 0),             // 中上
    new Point(24 * TileSize, 0)              // 右上
};

// 檢查生成點是否被占用
Rectangle spawnArea = new Rectangle(spawnPoint.X, spawnPoint.Y, 
                                    Tank.Size, Tank.Size);
bool canSpawn = !IsOccupied(spawnArea);
```

##### 敵軍類型機率分配

```csharp
EnemyType type;
int roll = random.Next(100);

if (roll < 40)       type = EnemyType.Basic;    // 40%
else if (roll < 60)  type = EnemyType.Fast;     // 20%
else if (roll < 80)  type = EnemyType.Power;    // 20%
else                 type = EnemyType.Armor;    // 20%
```

**機率分布理由**:
- 基本型最多 (40%): 保持遊戲基礎難度
- 其他類型均衡 (各20%): 提供變化性
- 隨關卡增加，敵軍總數不變，但密度提升

#### 7. 輸入處理系統

##### 持續按鍵檢測

```csharp
private HashSet<Keys> pressedKeys = new HashSet<Keys>();

private void Form1_KeyDown(object sender, KeyEventArgs e)
{
    pressedKeys.Add(e.KeyCode);
}

private void Form1_KeyUp(object sender, KeyEventArgs e)
{
    pressedKeys.Remove(e.KeyCode);
}

// 每幀檢查
private void HandleMovement()
{
    if (pressedKeys.Contains(Keys.Up) || pressedKeys.Contains(Keys.W))
        gameEngine.PlayerMove(Direction.Up);
    // ...
}
```

**優點**:
- 支持同時按多個方向鍵
- 平滑的連續移動
- 避免 KeyDown 事件延遲

##### 單次觸發按鍵

```csharp
private void Form1_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Space)
        gameEngine.PlayerShoot();  // 射擊
    
    if (e.KeyCode == Keys.P)
        TogglePause();             // 暫停
}
```

#### 8. 效能優化技術

##### 物件管理

```csharp
// 移除死亡物件，避免記憶體洩漏
Bullets.RemoveAll(b => !b.IsActive);
Explosions.RemoveAll(e => !e.IsActive);
PowerUps.RemoveAll(p => !p.IsActive);
```

##### 繪製優化

```csharp
// 草叢分層繪製（最後繪製，覆蓋坦克）
public void Draw(Graphics g)
{
    Map.Draw(g);              // 先繪製地形
    DrawTanksAndBullets(g);   // 繪製遊戲物件
    Map.DrawBushes(g);        // 最後繪製草叢
}
```

##### 碰撞優化

- 提前返回機制
- 僅檢測活動物件
- Tile-Based 檢測限制範圍

#### 9. 狀態機設計

```csharp
public enum GameState
{
    Title,          // 標題畫面
    Playing,        // 遊戲中
    Paused,         // 暫停
    GameOver,       // 遊戲結束
    LevelComplete   // 關卡完成
}

public void Update()
{
    if (State != GameState.Playing) return;
    // 只在 Playing 狀態更新遊戲邏輯
}
```

#### 10. 計時器系統

```csharp
public int FreezeTimer { get; set; }    // 凍結計時
public int ShieldTimer { get; set; }     // 護盾計時
public int SpawnTimer { get; set; }      // 生成計時

// 每幀遞減
if (FreezeTimer > 0) FreezeTimer--;
if (ShieldTimer > 0) ShieldTimer--;

// 秒數轉換: 60 幀 = 1 秒
ShieldTimer = 300;  // 5 秒無敵
```

### 演算法細節

#### 方向計算

```csharp
// 根據方向計算新位置
switch (dir)
{
    case Direction.Up:    newY -= Speed; break;
    case Direction.Down:  newY += Speed; break;
    case Direction.Left:  newX -= Speed; break;
    case Direction.Right: newX += Speed; break;
}
```

#### 子彈發射位置計算

```csharp
// 根據坦克方向計算子彈初始位置
float bulletX = X + Size/2 - Bullet.Size/2;
float bulletY = Y + Size/2 - Bullet.Size/2;

switch (Direction)
{
    case Direction.Up:
        bulletY = Y - Bullet.Size;
        break;
    case Direction.Right:
        bulletX = X + Size;
        break;
    // ...
}
```

#### 追蹤算法

```csharp
// 曼哈頓距離比較法
float dx = player.X - enemy.X;
float dy = player.Y - enemy.Y;

if (Math.Abs(dx) > Math.Abs(dy))
    // 水平距離較大，優先水平移動
else
    // 垂直距離較大，優先垂直移動
```

### 記憶體管理

#### Using 語句自動釋放

```csharp
using (Brush brush = new SolidBrush(color))
using (Pen pen = new Pen(color))
{
    g.DrawSomething(brush, pen);
}
// 自動調用 Dispose()
```

#### List 清理

```csharp
// 使用 RemoveAll 而非逐個刪除
Bullets.RemoveAll(b => !b.IsActive);
```

### 除錯技巧

#### HUD 資訊顯示

```csharp
// 即時顯示遊戲狀態
g.DrawString($"STAGE {Level}", font, brush, x, y);
g.DrawString($"LIVES: {Player.Lives}", font, brush, x, y);
```

#### 碰撞視覺化

```csharp
// 開發時可繪製碰撞框
g.DrawRectangle(Pens.Red, tank.GetBounds());
```

### 擴展建議

#### 可新增功能
1. **音效系統**: 使用 System.Media.SoundPlayer
2. **關卡編輯器**: 保存/載入地圖檔案
3. **多人模式**: 雙玩家協作
4. **排行榜**: 保存最高分
5. **更多關卡**: 增加地圖多樣性
6. **特殊敵軍**: 會掉落道具的特殊坦克
7. **動畫增強**: 坦克移動動畫、履帶轉動

#### 效能提升
1. 使用 Sprite Sheet 而非即時繪製
2. 實作物件池 (Object Pooling)
3. 空間分割 (Spatial Partitioning) 優化碰撞檢測

---

## 授權資訊

此專案為教學用途範例程式。

## 致謝

靈感來源於經典遊戲《坦克大戰》(Battle City, 1985)。
