using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Cell : MonoBehaviour {
	public bool isAlive = false;

	private SpriteRenderer sr;
	private Color aliveColor = new Color(0.7f, 1f, 0.7f); 
	private Color deadColor = new Color(0.1f, 0.1f, 0.1f); 

	void Awake() {
		sr = GetComponent<SpriteRenderer>();
	}

	public void SetAlive(bool alive) {
		isAlive = alive;
		UpdateVisual();
	}

	void UpdateVisual() {
		sr.color = isAlive ? aliveColor : deadColor;
	}
}
