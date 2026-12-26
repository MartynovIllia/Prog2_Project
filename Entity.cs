namespace Prog2_Project
{
    public abstract class Entity
    {
        
        protected string name = "";
        public string Name
        {
            get{return name;}
        }
        public Entity(string name)
        {
            this.name = name;
        }
    }
}