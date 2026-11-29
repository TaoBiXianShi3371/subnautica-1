namespace ECCLibrary.Examples;

internal class ExampleCreatureComponent : Creature
{
	public override void Start()
	{
		((Creature)this).Start();
		ErrorMessage.AddMessage("I'm an example creature!");
	}
}
