using UnityEngine;

public class GridManager : MonoBehaviour {
	[Header("Grid Settings")]
	public int width = 64;
	public int height = 36;
	public GameObject cellPrefab;
	public float cellSpacing = 1f;

	private Cell[,] grid;

	void Awake() {
		GenerateGrid();
	}

	public void GenerateGrid() {
    	grid = new Cell[width, height];
    	for (int x = 0; x < width; x++) {
        	for (int y = 0; y < height; y++) {
            	Vector3 pos = new Vector3(x * cellSpacing, y * cellSpacing, 0f);
            	GameObject obj = Instantiate(cellPrefab, pos, Quaternion.identity, transform);
            	obj.transform.localScale = Vector3.one * 0.9f;
            	obj.name = $"Cell_{x}_{y}";
            	Cell cell = obj.GetComponent<Cell>();
            	cell.SetAlive(false);
            	grid[x, y] = cell; 
        	} 
    	}
	}

	public void Randomize(float aliveProbability = 0.3f) {
		for (int x = 0; x < width; x++) {
			for (int y = 0; y < height; y++) {
				grid[x, y].SetAlive(Random.value < aliveProbability);
			}
		}
	}

	public void ClearGrid() {
		for (int x = 0; x < width; x++) {
			for (int y = 0; y < height; y++) {
				grid[x, y].SetAlive(false);
			}
		}
	}

	public void NextGeneration() {
		bool[,] next = new bool[width, height];
		for (int x = 0; x < width; x++) { 
			for (int y = 0; y < height; y++) {
				int aliveNeighbors = CountAliveNeighborsToroidal(x, y);
				bool alive = grid[x, y].isAlive;
				if (alive) {
					next[x, y] = (aliveNeighbors == 2 || aliveNeighbors == 3);
				} else {
					next[x, y] = (aliveNeighbors == 3);
				}
			}
		}
		for (int x = 0; x < width; x++) {
			for (int y = 0; y < height; y++) {
				grid[x, y].SetAlive(next[x, y]);
			}
		}
	}

	int CountAliveNeighborsToroidal(int x, int y) {
		int count = 0;
		for (int dx = -1; dx <= 1; dx++) {
			for (int dy = -1; dy <= 1; dy++) {
				if (dx == 0 && dy == 0) {
					continue;
				}
				int nx = x + dx;
				int ny = y + dy;
				if (nx < 0) {
					nx = width - 1;
				} else if (nx >= width) {
					nx = 0;
				}
				if (ny < 0) {
					ny = height - 1;
				} else if (ny >= height) {
					ny = 0;
				}
				if (grid[nx, ny].isAlive) {
					count++;
				}
			}
		}
		return count;
	}
	
	public Cell GetCellAtWorldPosition(Vector2 worldPos) {
		int x = Mathf.FloorToInt((worldPos.x + 0.5f * cellSpacing) / cellSpacing);
		int y = Mathf.FloorToInt((worldPos.y + 0.5f * cellSpacing) / cellSpacing);
		if (x >= 0 && y >= 0 && x < width && y < height) {
			return grid[x, y];
		}
		return null;
	}
}
