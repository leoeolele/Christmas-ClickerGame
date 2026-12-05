using Godot;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public partial class Node2d : Node2D
{
	private Label _labelContador;
	private Sprite2D _bolinha;
	private int _cliques = 0;
	private  int _bolinha_x;
	private int _bolinha_y;
	private Color[] _cores_bolinha = {Colors.Red, Colors.Blue, Colors.Yellow, Colors.Orange, Colors.Purple};
	private Color _bolinha_cor;
	private Timer _timer;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
			DateTime data = DateTime.Now;
			GD.Print($"Game start! {data}");

			_labelContador = GetNode<Label>("Label");
			_bolinha = GetNode<Sprite2D>("Bolinha");
			_timer = GetNode<Timer>("Timer");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

#region Eventos

		private void _on_button_pressed()
	{
		_cliques += 1;
		_labelContador.Text = ($"Cliques: {_cliques}");

		MoverBolinha();
	}

	private void _on_timer_timeout()
	{
		_bolinha.Visible = false;
	}

#endregion


	private void MoverBolinha()
	{
		_bolinha_x = GD.RandRange(0, 1050);
		_bolinha_y = GD.RandRange(150, 550);
		_bolinha.Position = new Vector2(_bolinha_x, _bolinha_y);

		int indice = GD.RandRange(0, _cores_bolinha.Length - 1);
		_bolinha_cor = _cores_bolinha[indice];
		_bolinha.Modulate = _bolinha_cor;

		_bolinha.Visible = true;

		_timer.Start(0.3);
	}
}
