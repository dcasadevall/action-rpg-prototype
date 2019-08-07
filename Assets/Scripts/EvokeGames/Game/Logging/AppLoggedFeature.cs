namespace EvokeGames.Debug {
    public class AppLoggedFeature {
        public static LoggedFeature Interaction { get { return new LoggedFeature("Interaction"); } }
        public static LoggedFeature Character { get { return new LoggedFeature("Character"); } }
        public static LoggedFeature Combat { get { return new LoggedFeature("Combat"); } }
        public static LoggedFeature Level { get { return new LoggedFeature("Level"); } } 
    }
}