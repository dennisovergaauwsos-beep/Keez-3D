extends Node3D
var players = 4
var turn = 0
var positions = []
var pawns = []
var hands = []
var selected = -1
var board: Node3D
var ui: VBoxContainer
var status: Label
var colors = [Color.FIREBRICK, Color.ROYAL_BLUE, Color.FOREST_GREEN, Color.GOLDENROD, Color.PURPLE, Color.CORAL]
var deck = []
var generation = 0
func _ready():
	var camera = Camera3D.new()
	add_child(camera)
	camera.position = Vector3(0,12,10)
	camera.look_at(Vector3.ZERO)
	camera.projection = Camera3D.PROJECTION_ORTHOGONAL
	camera.size = 13
	camera.current = true
	var light = DirectionalLight3D.new()
	add_child(light)
	light.rotation_degrees = Vector3(-55,-25,0)
	light.shadow_enabled = true
	var env = WorldEnvironment.new()
	env.environment = Environment.new()
	env.environment.background_mode = Environment.BG_COLOR
	env.environment.background_color = Color("#29221c")
	env.environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.environment.ambient_light_color = Color.WHITE
	env.environment.ambient_light_energy = 0.6
	add_child(env)
	var layer = CanvasLayer.new()
	add_child(layer)
	ui = VBoxContainer.new()
	layer.add_child(ui)
	ui.position = Vector2(12,12)
	start_game(4)
func wood(tint: Color) -> StandardMaterial3D:
	var image = Image.create(256,256,false,Image.FORMAT_RGB8)
	var noise = FastNoiseLite.new()
	noise.frequency = 0.06
	for y in range(256):
		for x in range(256):
			var n = noise.get_noise_2d(x,y*0.12)
			var g = 0.82 + 0.12*n + 0.06*sin(x*0.6+n*7)
			image.set_pixel(x,y,Color(tint.r*g,tint.g*g,tint.b*g))
	var m = StandardMaterial3D.new()
	m.albedo_texture = ImageTexture.create_from_image(image)
	m.roughness = 0.48
	return m
func cylinder(parent: Node3D, at: Vector3, radius: float, height: float, mat: Material, top: float = -1) -> MeshInstance3D:
	var node = MeshInstance3D.new()
	var mesh = CylinderMesh.new()
	mesh.bottom_radius = radius
	mesh.top_radius = radius if top < 0 else top
	mesh.height = height
	node.mesh = mesh
	node.material_override = mat
	parent.add_child(node)
	node.position = at
	return node
func ring(i: int, radius: float = 4.65) -> Vector3:
	var a = TAU*i/(players*16)
	return Vector3(cos(a)*radius,0.24,sin(a)*radius)
func start_game(n: int):
	generation += 1
	players = n
	turn = 0
	selected = -1
	if is_instance_valid(board):
		board.queue_free()
	board = Node3D.new()
	add_child(board)
	positions.clear()
	pawns.clear()
	hands.clear()
	deck.clear()
	var brown = wood(Color("#ad7948"))
	var dark = wood(Color("#392115"))
	cylinder(board,Vector3.ZERO,5.5,0.42,brown)
	for i in range(players*16):
		cylinder(board,ring(i),0.15,0.025,dark)
	for p in range(players):
		positions.append([-1,-1,-1,-1])
		pawns.append([])
		hands.append([])
		var mat = wood(colors[p])
		for i in range(4):
			cylinder(board,ring(p*16,3.8-i*0.52),0.19,0.03,mat)
			var pawn = Node3D.new()
			board.add_child(pawn)
			cylinder(pawn,Vector3(0,0.08,0),0.18,0.16,mat)
			cylinder(pawn,Vector3(0,0.29,0),0.14,0.32,mat,0.09)
			var head = MeshInstance3D.new()
			var sphere = SphereMesh.new()
			sphere.radius = 0.13
			sphere.height = 0.26
			head.mesh = sphere
			head.material_override = mat
			pawn.add_child(head)
			head.position.y = 0.52
			pawns[p].append(pawn)
		for i in range(5):
			hands[p].append(draw_card())
	refresh()
	menu()
func draw_card() -> int:
	if deck.is_empty():
		for s in range(4):
			for c in range(1,14):
				deck.append(c)
		deck.shuffle()
	return deck.pop_back()
func refresh():
	for p in range(players):
		for i in range(4):
			var n = positions[p][i]
			var v = ring(p*16,2.1)
			if n < 0:
				v += Vector3(-v.z,0,v.x).normalized()*(i-1.5)*0.45
			elif n >= players*16:
				v = ring(p*16,3.8-(n-players*16)*0.52)
			else:
				v = ring((p*16+n)%(players*16))
			pawns[p][i].position = v
func target(p: int,i: int,c: int) -> int:
	var n = positions[p][i]
	var length = players*16
	if n < 0:
		if c != 1 and c != 13:
			return -2
		n = 0
	else:
		if c == 4 and n >= length:
			return -2
		n += -4 if c == 4 else c
		if n < 0:
			n += length
	if n >= length+4 or n in positions[p]:
		return -2
	return n
func move(p: int,i: int,ci: int) -> bool:
	var n = target(p,i,hands[p][ci])
	if n == -2:
		return false
	positions[p][i] = n
	var length = players*16
	if n < length:
		for q in range(players):
			if q == p:
				continue
			for j in range(4):
				var other = positions[q][j]
				if other >= 0 and other < length and (q*16+other)%length == (p*16+n)%length:
					positions[q][j] = -1
	hands[p].remove_at(ci)
	refresh()
	advance()
	return true
func advance():
	if positions[turn].all(func(n): return n >= players*16):
		menu("Speler %d wint!" % (turn+1),true)
		return
	if hands[turn].is_empty():
		for i in range(5):
			hands[turn].append(draw_card())
	turn = (turn+1)%players
	selected = -1
	menu()
	if turn != 0:
		var token = generation
		await get_tree().create_timer(0.7).timeout
		if token == generation:
			bot_move()
func bot_move():
	var best = -999
	var choice = Vector2i(-1,-1)
	for c in range(hands[turn].size()):
		for i in range(4):
			var n = target(turn,i,hands[turn][c])
			if n == -2:
				continue
			var score = n if n >= players*16 else hands[turn][c]
			if positions[turn][i] < 0:
				score += 15
			if score > best:
				best = score
				choice = Vector2i(i,c)
	if choice.x >= 0:
		move(turn,choice.x,choice.y)
	else:
		hands[turn].remove_at(0)
		advance()
func button(row: Control, title: String, action: Callable):
	var b = Button.new()
	b.text = title
	b.custom_minimum_size = Vector2(64,40)
	row.add_child(b)
	b.pressed.connect(action)
func menu(message: String = "", finished: bool = false):
	for child in ui.get_children():
		ui.remove_child(child)
		child.queue_free()
	var label = Label.new()
	label.text = message if message != "" else ("Jouw beurt" if turn == 0 else "Speler %d denkt na" % (turn+1))
	ui.add_child(label)
	var modes = HBoxContainer.new()
	ui.add_child(modes)
	for n in [2,4,6]:
		button(modes,"%d spelers" % n,func(): start_game(n))
	if turn != 0 or finished:
		return
	var cards = HBoxContainer.new()
	ui.add_child(cards)
	for c in range(hands[0].size()):
		button(cards,("* " if selected == c else "")+str(hands[0][c]),func(): selected=c; menu())
	var row = HBoxContainer.new()
	ui.add_child(row)
	for i in range(4):
		button(row,"Pion %d" % (i+1),func():
			if selected >= 0:
				if not move(0,i,selected):
					menu("Deze zet kan niet"))
	button(row,"Pas",func(): hands[0].remove_at(0); advance())
