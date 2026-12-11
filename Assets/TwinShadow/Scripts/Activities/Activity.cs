namespace AsDawnsLightFades
{
    /// <summary>
    /// คลาสแม่ (abstract) ของสิ่งที่ผู้เล่นทำในเกม: สืบสวน จีบ และพิธีรำลึก
    /// GameManager เรียก Begin() โดยไม่ต้องรู้ว่าเป็นกิจกรรมแบบไหน (polymorphism)
    /// </summary>
    public abstract class Activity
    {
        protected readonly GameManager game;

        protected Activity(GameManager game) => this.game = game;

        protected GameState State => game.State;
        protected CaseFile Case => game.Case;
        protected StageView Stage => game.Stage;
        protected DialogueBox Dialogue => game.Dialogue;
        protected UiFactory Ui => game.Ui;
        protected SoundManager Sound => game.Sound;

        /// <summary>เริ่มกิจกรรม</summary>
        public abstract void Begin();
    }
}
