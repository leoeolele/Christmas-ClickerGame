using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class Node2d : Node2D
{
	private Label _labelContador;
	private int _cliques = 0;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
			GD.Print("Hello world!");
			_labelContador = GetNode<Label>("Label");
			
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

		private void _on_button_pressed()
	{
		_cliques += 1;
		_labelContador.Text = ($"Cliques: {_cliques}");
	}
}
