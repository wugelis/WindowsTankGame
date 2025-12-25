namespace WindowsTankGame
{
    /// <summary>
    /// 地圖方塊類型
    /// </summary>
    public enum TileType
    {
        Empty,      // 空地
        Brick,      // 磚塊 (可被摧毀)
        Steel,      // 鋼鐵 (不可摧毀)
        Water,      // 水 (不可通過)
        Bush,       // 草叢 (可通過但隱藏)
        Ice,        // 冰面 (滑動)
        Base        // 基地 (要保護的目標)
    }
}
