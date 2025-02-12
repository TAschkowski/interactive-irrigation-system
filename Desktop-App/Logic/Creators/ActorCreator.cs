namespace Desktop_App.Logic.Creators
{
    /// <summary>
    /// A creator class that specifies on providing new Actors.
    /// </summary>
    internal class ActorCreator : ItemCreator, ICreator
    {
        public int ActorPort { get; set; }

        public ActorCreator(int port = 0) : base()
        {
            this.ItemName = "No-name actor";
            this.ActorPort = port;
        }

        /// <summary>
        /// Creates an Actor out of predefined properties.
        /// </summary>
        /// <returns>An Actor with set name/description and port.</returns>
        public override Item CreateItem()
        {
            Actor actor = new Actor(this.ActorPort, this.ItemId);

            actor.Name = this.ItemName;
            actor.Description = this.ItemDescription;

            return actor;
        }
    }
}