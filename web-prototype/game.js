// 3D prototype using Three.js
const canvas = document.getElementById('c');
const uiInfo = document.getElementById('info');

// Renderer
const renderer = new THREE.WebGLRenderer({ canvas, antialias: true });
renderer.setPixelRatio(window.devicePixelRatio);
renderer.setSize(window.innerWidth, window.innerHeight);

// Scene & Camera
const scene = new THREE.Scene();
scene.background = new THREE.Color(0x101217);
const camera = new THREE.PerspectiveCamera(60, window.innerWidth / window.innerHeight, 0.1, 1000);

// Lights
const hemi = new THREE.HemisphereLight(0xffffff, 0x444444, 0.6);
hemi.position.set(0, 50, 0);
scene.add(hemi);
const dir = new THREE.DirectionalLight(0xffffff, 0.8);
dir.position.set(-10, 30, 10);
dir.castShadow = true;
scene.add(dir);

// Ground
const gridSize = 200;
const grid = new THREE.GridHelper(gridSize, gridSize / 2, 0x1b1f2a, 0x1b1f2a);
scene.add(grid);
const groundGeo = new THREE.PlaneGeometry(gridSize, gridSize);
const groundMat = new THREE.MeshStandardMaterial({ color: 0x0f1216 });
const ground = new THREE.Mesh(groundGeo, groundMat);
ground.rotation.x = -Math.PI / 2;
ground.receiveShadow = true;
scene.add(ground);

// Procedural car (replaceable by GLTF Audi R8)
function makeCarMesh() {
  const car = new THREE.Group();

  const bodyGeo = new THREE.BoxGeometry(2.2, 0.5, 4);
  const bodyMat = new THREE.MeshStandardMaterial({ color: 0xff4d4d, metalness: 0.4, roughness: 0.3 });
  const body = new THREE.Mesh(bodyGeo, bodyMat);
  body.position.y = 0.45;
  body.castShadow = true;
  car.add(body);

  // Roof (slight taper)
  const roofGeo = new THREE.BoxGeometry(1.4, 0.35, 1.6);
  const roof = new THREE.Mesh(roofGeo, bodyMat);
  roof.position.set(0, 0.75, 0);
  roof.castShadow = true;
  car.add(roof);

  // Wheels
  const wheelGeo = new THREE.CylinderGeometry(0.35, 0.35, 0.3, 16);
  const wheelMat = new THREE.MeshStandardMaterial({ color: 0x111111, metalness: 0.1, roughness: 0.7 });
  const wheelPositions = [
    [-0.9, 0.2, -1.5], [0.9, 0.2, -1.5],
    [-0.9, 0.2, 1.3], [0.9, 0.2, 1.3]
  ];
  wheelPositions.forEach(p => {
    const w = new THREE.Mesh(wheelGeo, wheelMat);
    w.rotation.z = Math.PI / 2;
    w.position.set(p[0], p[1], p[2]);
    w.castShadow = true;
    car.add(w);
  });

  return car;
}

const car = makeCarMesh();
scene.add(car);

// Car state (local-space velocities)
let carState = {
  forward: 0,
  lateral: 0,
  angle: 0,
  angularVel: 0
};

// Tuning
const T = {
  acceleration: 0.12,
  maxSpeed: 1.6,
  steering: 0.03,
  grip: 0.85,
  driftGrip: 0.5,
  damping: 0.98
};

// Input
const keys = {};
window.addEventListener('keydown', (e) => { keys[e.key.toLowerCase()] = true; });
window.addEventListener('keyup', (e) => { keys[e.key.toLowerCase()] = false; });

// Resize
window.addEventListener('resize', () => {
  renderer.setSize(window.innerWidth, window.innerHeight);
  camera.aspect = window.innerWidth / window.innerHeight;
  camera.updateProjectionMatrix();
});

// Camera follow
function updateCamera() {
  const offset = new THREE.Vector3(0, 4, -8).applyAxisAngle(new THREE.Vector3(0,1,0), carState.angle);
  const targetPos = new THREE.Vector3().copy(car.position).add(offset);
  camera.position.lerp(targetPos, 0.12);
  const lookAt = new THREE.Vector3().copy(car.position).add(new THREE.Vector3(0, 1.2, 0));
  camera.lookAt(lookAt);
}

// Main update loop
let last = performance.now();
function loop(now) {
  const dt = Math.min(0.033, (now - last) / 1000);
  last = now;

  // Controls
  const forward = (keys['w'] || keys['arrowup']) ? 1 : 0;
  const back = (keys['s'] || keys['arrowdown']) ? 1 : 0;
  const left = (keys['a'] || keys['arrowleft']) ? 1 : 0;
  const right = (keys['d'] || keys['arrowright']) ? 1 : 0;
  const drifting = keys['shift'];

  // Update forward velocity
  const drive = forward - back;
  carState.forward += drive * T.acceleration;
  carState.forward = Math.max(-T.maxSpeed * 0.6, Math.min(T.maxSpeed, carState.forward));

  // Steering
  const speedFactor = Math.max(0.25, Math.abs(carState.forward) / T.maxSpeed);
  const steerInput = right - left;
  carState.angularVel = carState.angularVel * 0.85 + steerInput * T.steering * speedFactor;
  carState.angle += carState.angularVel;

  // Lateral damping (drift)
  carState.lateral *= drifting ? T.driftGrip : T.grip;

  // Simple slip when steering at speed: generate lateral velocity
  carState.lateral += carState.angularVel * Math.sign(carState.forward) * 0.06;

  // Move car in world space
  const forwardVec = new THREE.Vector3(Math.sin(carState.angle), 0, Math.cos(carState.angle)).multiplyScalar(carState.forward);
  const lateralVec = new THREE.Vector3(Math.sin(carState.angle + Math.PI/2), 0, Math.cos(carState.angle + Math.PI/2)).multiplyScalar(carState.lateral);
  const delta = new THREE.Vector3().addVectors(forwardVec, lateralVec).multiplyScalar(dt * 60);
  car.position.add(delta);
  car.rotation.y = carState.angle;

  // Damping
  carState.forward *= T.damping;
  carState.angularVel *= 0.92;

  // UI
  const speedKph = Math.hypot(carState.forward, carState.lateral) * 60;
  uiInfo.textContent = `Speed: ${Math.round(speedKph)} km/h   |   Drift: ${Math.abs(carState.lateral).toFixed(2)}`;

  // Camera
  updateCamera();

  renderer.render(scene, camera);
  requestAnimationFrame(loop);
}

// init
car.position.set(0, 0, 0);
carState.angle = -Math.PI/2;
camera.position.set(0, 4, 8);
camera.lookAt(car.position);
last = performance.now();
requestAnimationFrame(loop);

// Quick instructions: focus canvas and use keys
canvas.addEventListener('mousedown', () => { canvas.focus(); });

// Note: To use a GLTF Audi R8 model, load it with `THREE.GLTFLoader` and replace `car` group.
