namespace GameMode.LevelLogic.framework {
    
    //subactions within a wave
    public abstract class WaveStage {

        public virtual void OnEnter() { }

        public virtual void OnExit() { }

        public abstract bool IsDone();

        public virtual void Tick() { }
    }
    
    
    
    
    
    
    
    
}