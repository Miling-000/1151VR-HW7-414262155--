 
1151VR-HW4-414262155-戴泊如
Unity截圖

Visual Studio截圖

GitHub
https://github.com/Miling-000/1151VR-HW7-414262155--.git
YouTube
https://youtu.be/44dGRtZcd2s
製作流程
場景 : 
3D模型下載
調整大小和位置
調整相機位置 
場景中加入plane（做落地判斷）
角色控制器 : 
建立C#檔案 : 使腳色可以左右鍵移動
以Keyboard.current.(按鍵).isPressed可以判斷是否持續按著按鍵而能不停移動
掉落物 : 
建立C#檔案
使coin自動掉落，到達一定高度(y<0)後自動銷毀
因為有些物件的偵測中心不在中間，所以有使用public Vector3 centerOffset = Vector3.zero、Vector3 coinCenter = transform.TransformPoint(centerOffset)去設置碰撞中心
偵測方式為計算掉落物和玩家的距離(圓周方式計算)(distance < radius + radius2)
偵測到碰撞後呼叫AddScore()加分，並destory掉落物
建立 Prefab 與產生器（Factory）- Coin : 
建立coin的prefab
建立itemGenerator(empty object)並放入生成的C#
建立C#檔案 : 
設置可在unity調節的public xMin、xMax作為隨機掉落的範圍，使用Random.Range(xMin, xMax)
宣告index去隨機決定掉落物種類，使用Random.Range(0, coinPrefabs.Length)(掉落物種類宣告為陣列)
決定分數也使用index獲得對應得分
建立 UI : 
建立時間和分數的UI(Canvas)、調整位置(顯示在右上)
以GameDirector控制分數和時間增減
GameDirector : 
宣告控制時間、分數、UI的物件、是否開始生成的boolean變數
判斷接住的是coin種類去做分數的調整
時間起始設為60秒，每次開啟關卡重置






過程優化/問題排除

判定範圍過大


改變radius的值(判斷圓周)從2降至1.1

銀幣的Z軸一直歪掉卻找不到原因
因為銀幣最初的model是非正常角度，為方便使用銅像的script做掉落而新增empty object將其放在裡面，但新增的object和model本身沒有對齊、碰撞偵測球也沒有對齊，調整為相同值就可以了


檢查發現所有coin的碰撞判斷位置都不對
因prefab、model、碰撞偵測位置不同，所以會歪掉，全部設為0就正常了
UI放置位置
將Canvas的設置Render Mode改為Screen Space - Overlay就可以在變更畫面視角後一同移動
因money的最大值不穩定所以將原預設右上角改為左上角顯示



相關操作 
以左右方向鍵去操作角色接住coin



