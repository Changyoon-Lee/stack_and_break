# Kenney Tiny Town 에셋 사용 가이드

## 📦 에셋 정보

- **타일 크기**: 16px × 16px
- **타일 간격**: 1px
- **타일맵 시트**: 12 × 11 = 132 타일
- **개별 타일**: 132개 (tile_0000.png ~ tile_0131.png)

---

## 🚀 Unity에서 설정하기

### 1단계: 에셋을 Unity 프로젝트로 이동

1. `kenney_tiny-town` 폴더를 `Assets/Art/` 폴더로 복사하거나 이동
2. Unity 에디터에서 자동으로 임포트됩니다

**권장 경로**: `Assets/Art/kenney_tiny-town/`

---

### 2단계: 타일맵 시트 설정 (배경/맵용)

#### 2-1. 타일맵 시트 임포트 설정

1. `Tilemap/tilemap.png` 또는 `tilemap_packed.png` 선택
2. Inspector에서 다음 설정:
   - **Texture Type**: `Sprite (2D and UI)`
   - **Sprite Mode**: `Multiple`
   - **Pixels Per Unit**: `16` (타일 크기와 동일)
   - **Filter Mode**: `Point (no filter)` (픽셀 아트용)
   - **Compression**: `None` (선택사항, 품질 우선 시)

3. **Apply** 클릭

#### 2-2. Sprite Editor에서 타일 자동 슬라이싱

1. Inspector에서 **Sprite Editor** 버튼 클릭
2. **Slice** 메뉴 선택
3. **Type**: `Grid By Cell Count`
4. **Column & Row**: `12` × `11` (타일맵 시트 크기)
5. **Pixel Size**: `17` × `17` (16px 타일 + 1px 간격)
6. **Offset**: `0` × `0`
7. **Padding**: `0` × `0`
8. **Apply** 클릭

#### 2-3. Tile Palette 생성

1. **Window > 2D > Tile Palette** 열기
2. **Create New Palette** 클릭
3. 이름: "TinyTownPalette"
4. 저장 위치: `Assets/Art/kenney_tiny-town/TilePalette/`
5. 타일맵 시트에서 슬라이싱된 스프라이트들을 팔레트로 드래그

---

### 3단계: 개별 타일 설정 (게임 오브젝트용)

#### 3-1. 개별 타일 임포트 설정

1. `Tiles/` 폴더의 모든 이미지 선택
2. Inspector에서 일괄 설정:
   - **Texture Type**: `Sprite (2D and UI)`
   - **Sprite Mode**: `Single`
   - **Pixels Per Unit**: `16`
   - **Filter Mode**: `Point (no filter)`
   - **Max Size**: `16` (타일 크기와 동일)

3. **Apply** 클릭

#### 3-2. 타일 분류 및 사용

개별 타일들을 게임 오브젝트로 사용:

**플레이어용 타일**:
- `tile_0000.png` ~ `tile_0009.png` (캐릭터 스프라이트)

**상자/구조물용 타일**:
- `tile_0010.png` ~ `tile_0050.png` (상자, 구조물)

**열쇠/아이템용 타일**:
- `tile_0051.png` ~ `tile_0070.png` (열쇠, 아이템)

**배경/바닥 타일**:
- `tile_0071.png` ~ `tile_0131.png` (바닥, 벽, 배경)

---

### 4단계: 게임 씬에 타일맵 배치

#### 4-1. Tilemap GameObject 생성

1. Hierarchy에서 우클릭
2. **2D Object > Tilemap > Rectangular** 선택
3. 자동으로 다음이 생성됩니다:
   - `Grid` (부모)
   - `Tilemap` (자식)

#### 4-2. 타일맵 그리기

1. **Tile Palette** 창 열기
2. 원하는 타일 선택
3. **Paint** 도구로 씬에 그리기
4. **Erase** 도구로 지우기

---

### 5단계: 게임 오브젝트에 스프라이트 할당

#### 5-1. Player 프리팹에 스프라이트 할당

1. `Prefabs/Player/Player.prefab` 열기
2. `SpriteRenderer` 컴포넌트의 **Sprite** 필드에
   - `Tiles/tile_0000.png` (또는 원하는 플레이어 스프라이트) 할당

#### 5-2. Box 프리팹에 스프라이트 할당

1. `Prefabs/Box/Box.prefab` 열기
2. `SpriteRenderer` 컴포넌트의 **Sprite** 필드에
   - `Tiles/tile_0010.png` ~ `tile_0020.png` 중 상자 스프라이트 할당

#### 5-3. RewardDrop 프리팹에 스프라이트 할당

1. `Prefabs/Rewards/RewardDrop.prefab` 열기
2. `RewardDrop` 스크립트의 스프라이트 필드에:
   - **Key Sprite**: `Tiles/tile_0051.png` (열쇠 스프라이트)
   - **Weapon Sprite**: `Tiles/tile_0052.png` (무기 스프라이트)
   - **Pet Sprite**: `Tiles/tile_0053.png` (펫 스프라이트)

#### 5-4. Pet 프리팹에 스프라이트 할당

1. `Prefabs/Pet/Pet.prefab` 열기
2. `SpriteRenderer` 컴포넌트의 **Sprite** 필드에
   - `Tiles/tile_0054.png` ~ `tile_0060.png` 중 펫 스프라이트 할당

---

## 🎨 타일맵 레이어 구성 (권장)

게임 씬에서 여러 타일맵 레이어를 사용하는 것을 권장합니다:

1. **Background Layer** (배경)
   - 바닥, 벽 등 배경 타일
   - Sorting Layer: `Background`
   - Order in Layer: `0`

2. **Ground Layer** (바닥)
   - 플레이어가 걷는 바닥
   - Sorting Layer: `Default`
   - Order in Layer: `0`

3. **Decoration Layer** (장식)
   - 구조물, 장식물
   - Sorting Layer: `Default`
   - Order in Layer: `1`

4. **Collision Layer** (충돌)
   - 충돌 감지용 (보이지 않음)
   - `TilemapCollider2D` 추가
   - Sorting Layer: `Default`
   - Order in Layer: `-1`

---

## 📋 체크리스트

- [ ] 에셋을 `Assets/Art/kenney_tiny-town/`로 이동
- [ ] 타일맵 시트 임포트 설정 완료 (Multiple, 16 Pixels Per Unit)
- [ ] Sprite Editor에서 타일 자동 슬라이싱 완료
- [ ] Tile Palette 생성 및 타일 추가 완료
- [ ] 개별 타일 임포트 설정 완료 (Single, 16 Pixels Per Unit)
- [ ] Tilemap GameObject 생성 완료
- [ ] Player 프리팹에 스프라이트 할당
- [ ] Box 프리팹에 스프라이트 할당
- [ ] RewardDrop 프리팹에 스프라이트 할당
- [ ] Pet 프리팹에 스프라이트 할당

---

## 💡 팁

1. **타일 크기 일관성**: 모든 스프라이트의 Pixels Per Unit을 16으로 통일
2. **필터 모드**: 픽셀 아트는 `Point (no filter)` 사용
3. **타일맵 크기**: 큰 맵을 만들 때는 여러 타일맵으로 분할
4. **스프라이트 아틀라스**: 성능 최적화를 위해 스프라이트 아틀라스 사용 고려
5. **타일 참조**: Preview.png와 Sample.png를 참고하여 타일 용도 파악

---

## 🔍 타일 찾기 팁

Preview.png와 Sample.png 파일을 확인하여:
- 어떤 타일이 어떤 용도인지 확인
- 게임에 맞는 타일 선택
- 타일 번호를 메모하여 재사용

---

## 📝 추가 설정 (선택사항)

### Sorting Layer 설정

1. **Edit > Project Settings > Tags and Layers**
2. **Sorting Layers** 섹션에서:
   - Background
   - Default
   - Foreground
   추가

### 타일맵 충돌 설정

1. Tilemap GameObject 선택
2. **Add Component > Tilemap Collider 2D**
3. 충돌이 필요한 타일만 체크

### 타일맵 렌더러 설정

1. Tilemap GameObject 선택
2. **Tilemap Renderer** 컴포넌트에서:
   - **Mode**: `Individual` (각 타일 개별 렌더링)
   - **Sort Order**: 레이어 순서 설정

