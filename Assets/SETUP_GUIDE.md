# 게임 개발 세팅 가이드

## 🎮 개발 순서 (권장)

### 1단계: 맵 타일 작업 (가장 먼저)
**왜 먼저?** 게임 화면을 보기 위해 필요합니다.

#### 작업 내용:
1. **타일맵 시트 설정**
   - `Assets/Art/kenney_tiny-town/Tilemap/tilemap.png` 선택
   - Inspector: Texture Type = `Sprite (2D and UI)`, Sprite Mode = `Multiple`
   - Pixels Per Unit = `16`, Filter Mode = `Point (no filter)`
   - Sprite Editor 열기 → Slice → Grid By Cell Size
     - Column: `12`, Row: `11`
     - Cell Size: `17` × `17`
   - Apply 클릭

2. **개별 타일 설정**
   - `Assets/Art/kenney_tiny-town/Tiles/` 폴더의 모든 이미지 선택
   - Inspector: Texture Type = `Sprite (2D and UI)`, Sprite Mode = `Single`
   - Pixels Per Unit = `16`, Filter Mode = `Point (no filter)`
   - Apply 클릭

3. **Tile Palette 생성**
   - Window > 2D > Tile Palette
   - Create New Palette → 이름: "TinyTownPalette"
   - 슬라이싱된 타일들을 팔레트로 드래그

4. **게임 씬에 타일맵 배치**
   - Hierarchy에서 우클릭 → 2D Object > Tilemap > Rectangular
   - Tile Palette에서 타일 선택하여 맵 그리기
   - 바닥 타일부터 시작 (tile_0071.png ~ tile_0131.png)

**예상 시간**: 30분 ~ 1시간

---

### 2단계: 프리팹 스프라이트 할당
**왜 다음?** 게임 오브젝트가 보여야 테스트 가능합니다.

#### 작업 내용:
1. **Player 프리팹**
   - `Prefabs/Player/Player.prefab` 열기
   - SpriteRenderer > Sprite: `tile_0000.png` ~ `tile_0009.png` 중 선택

2. **Box 프리팹**
   - `Prefabs/Box/Box.prefab` 열기
   - SpriteRenderer > Sprite: `tile_0010.png` ~ `tile_0020.png` 중 선택

3. **Pet 프리팹**
   - `Prefabs/Pet/Pet.prefab` 열기
   - SpriteRenderer > Sprite: `tile_0054.png` ~ `tile_0060.png` 중 선택

4. **RewardDrop 프리팹**
   - `Prefabs/Rewards/RewardDrop.prefab` 열기
   - SpriteRenderer > Sprite: 기본 스프라이트
   - RewardDrop 스크립트:
     - Key Sprite: `tile_0051.png`
     - Weapon Sprite: `tile_0052.png`
     - Pet Sprite: `tile_0053.png`

**예상 시간**: 10분

---

### 3단계: 게임 씬 설정
**왜 다음?** 게임을 실행해서 테스트하기 위해 필요합니다.

#### 작업 내용:
1. **Unity 메뉴에서 씬 설정**
   - StackAndBreak > Setup Game Scene 실행
   - 자동으로 매니저들과 기본 오브젝트 생성

2. **프리팹 할당**
   - RewardManager > Reward Drop Prefab: `RewardDrop.prefab`
   - PetManager > Pet Prefab: `Pet.prefab`
   - BoxSpawner > Box Prefab: `Box.prefab`

3. **게임 실행 테스트**
   - Play 버튼 클릭
   - Player가 보이고 이동이 되는지 확인
   - Box가 보이고 공격이 되는지 확인

**예상 시간**: 15분

---

### 4단계: UI 작업 (나중에)
**왜 나중에?** 게임플레이가 작동하는지 먼저 확인한 후 UI를 만드는 것이 효율적입니다.

#### 작업 내용:
1. **Canvas 생성**
   - Hierarchy 우클릭 → UI > Canvas
   - Canvas Scaler 추가 (Screen Space - Overlay)

2. **KeyUI 만들기**
   - Canvas 하위에 GameObject 생성 → "KeyUI"
   - KeyUI 스크립트 추가
   - Text 2개 추가: Box Level Text, Key Count Text
   - Image 1개: Key Icon
   - 스크립트에 UI 요소 할당

3. **InventoryUI 만들기** (I 키)
   - Canvas 하위에 GameObject 생성 → "InventoryUI"
   - InventoryUI 스크립트 추가
   - Panel, Tab 버튼들, Container들 생성
   - 스크립트에 UI 요소 할당

4. **기타 UI들**
   - CardSelectionUI
   - PlayerInfoUI
   - MatchingUI (온라인 게임용)

**예상 시간**: 2~3시간 (UI 복잡도에 따라)

---

## 🌐 서버 구동

### 서버는 별도로 구동해야 합니다

현재 코드를 보면:
- **WebSocket 서버**: `ws://localhost:3001`
- **NetworkManager.cs**에서 서버에 연결 시도

### 서버 구동 방법

#### 옵션 1: Node.js 서버 (권장)
서버 코드가 별도로 필요합니다. 예시:

```javascript
// server.js
const WebSocket = require('ws');
const wss = new WebSocket.Server({ port: 3001 });

wss.on('connection', (ws) => {
  console.log('Client connected');
  
  ws.on('message', (message) => {
    console.log('Received:', message);
    // 메시지 처리 로직
  });
  
  ws.on('close', () => {
    console.log('Client disconnected');
  });
});

console.log('WebSocket server running on ws://localhost:3001');
```

**실행 방법**:
```bash
npm install ws
node server.js
```

#### 옵션 2: 서버 없이 테스트 (오프라인 모드)
서버 없이도 게임플레이 테스트는 가능합니다:
- NetworkManager 연결 실패해도 게임은 실행됨
- 단, 멀티플레이어 기능은 작동하지 않음
- 싱글플레이어 테스트는 가능

#### 옵션 3: 서버 코드 요청
서버 코드가 필요하면 알려주세요. 기본적인 WebSocket 서버 코드를 작성해드릴 수 있습니다.

---

## 📋 체크리스트

### 지금 바로 할 것 (우선순위)
- [ ] 타일맵 시트 슬라이싱
- [ ] 개별 타일 임포트 설정
- [ ] Tile Palette 생성
- [ ] 게임 씬에 바닥 타일 배치
- [ ] 프리팹 스프라이트 할당
- [ ] 게임 씬 설정 (Setup Game Scene)
- [ ] 프리팹 할당 (RewardManager, PetManager, BoxSpawner)
- [ ] 게임 실행 테스트

### 나중에 할 것
- [ ] UI 생성 및 연결
- [ ] 서버 구동 및 테스트
- [ ] 멀티플레이어 테스트

---

## 💡 팁

1. **타일 작업부터**: 맵이 없으면 게임을 볼 수 없습니다
2. **프리팹 스프라이트**: 스프라이트가 없으면 오브젝트가 보이지 않습니다
3. **서버는 나중에**: 싱글플레이어 테스트가 가능하면 서버는 나중에 해도 됩니다
4. **UI는 마지막**: 게임플레이가 작동하는지 확인한 후 UI를 만드는 것이 효율적입니다

---

## 🚀 빠른 시작 (5분)

가장 빠르게 게임을 보려면:

1. **타일맵 시트 슬라이싱** (2분)
2. **프리팹 스프라이트 할당** (2분)
3. **Setup Game Scene 실행** (1분)
4. **Play 버튼 클릭** → 게임 확인!

UI와 서버는 게임플레이가 작동하는지 확인한 후 작업하세요.


