public interface IState
{
    void Enter();
    void Exit();
    void Update();
    
    void FixedUpdate();
}



//이상현상이 있는 맵일 때 뒤로 돌아서 가면 

//이상현상이 없는데 뒤로 가면 



//0 경우 
// 1. 이상현상이 없는데 , 2. 이상현상이 있는데 뒤로 안감
