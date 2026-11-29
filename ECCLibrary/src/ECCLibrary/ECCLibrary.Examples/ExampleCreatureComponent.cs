namespace ECCLibrary.Examples;

internal class ExampleCreatureComponent : Creature
{
	public override void Start()
	{
		base.Start();
		ErrorMessage.AddMessage("I'm an example creature!");
	}
}
