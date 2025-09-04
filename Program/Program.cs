namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 'C#'
            // C++과 C#은 모두 멀티 패러다임 언어지만, C#은 객체지향 스타일이 중심

            // 값 타입 (Value Types)
            // bool, byte, char, short, int, long, float, double, decimal, struct, enum

            // 참조 타입 (Reference Types)
            // string, class, interface, delegate, array, object
            #endregion

            #region 가비지 컬렉터
            // 프로그램이 실행되는 도중에, 더 이상 사용되지 않는 메모리를
            // 자동으로 탐색하여 해제하는 기능입니다.

            Stat stat = new Stat();

            stat.Wisdom = 5;
            stat.Strength = 5;
            stat.Dexterity = 10;
            stat.Intelligence = 15;

            stat.Describe();
            #endregion
        }
    }
}