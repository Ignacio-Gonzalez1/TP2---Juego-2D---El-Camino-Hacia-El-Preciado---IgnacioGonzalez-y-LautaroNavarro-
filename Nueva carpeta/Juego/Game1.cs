using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Input;

namespace Juego;

public class Game1 : Core
{
    private AnimatedSprite _Prota;
    private Vector2 _ProtaPosition;
    private const float MOVEMENT_SPEED = 5.0f;
    private const float JUMP_INITIAL_VELOCITY = 636.4f;
    private const float JUMP_GRAVITY = 900.0f;
    private const float FALL_GRAVITY = 1200.0f;
    private const float MAX_FALL_SPEED = 600.0f;
    private static readonly Rectangle _ProtaCollisionBounds = new Rectangle(72, 92, 300, 420);
    private Tilemap _tilemap;
    private Rectangle _roomBounds;
    private Vector2 _cameraPosition;
    private float _jumpHeight;
    private float _jumpVelocity;
    private bool _hasJumpLanding;
    private float _jumpLandingY;
    private float _fallVelocity;

    public Game1() : base("El Camino Hacia El Preciado", 800, 600, false)
    {

    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        base.Initialize();
    }

    protected override void LoadContent()
    {
        TextureAtlas AtlasMoviPer = TextureAtlas.FromFile(Content, "images/atlas-definition.xml");

        _Prota = AtlasMoviPer.CreateAnimatedSprite("Prota-MoviDer");
        _Prota.Scale = new Vector2(0.125f, 0.125f);
        _tilemap = Tilemap.FromFile(Content, "images/tilemap-definition.xml");
        _tilemap.Scale = new Vector2(0.5f, 0.5f);

        int screenWidth = Core.Graphics.PreferredBackBufferWidth;
        int screenHeight = Core.Graphics.PreferredBackBufferHeight;
        _roomBounds = new Rectangle(
            0,
            0,
            (int)(_tilemap.Columns * _tilemap.TileWidth),
            (int)(_tilemap.Rows * _tilemap.TileHeight)
        );

        int centerRow = _tilemap.Rows / 2;
        int centerColumn = _tilemap.Columns / 2;
        Vector2 preferredPosition = new Vector2(
            centerColumn * _tilemap.TileWidth,
            centerRow * _tilemap.TileHeight);
        _ProtaPosition = FindPositionOnTile(-2, preferredPosition);
        UpdateCamera();
    }

    protected override void Update(GameTime gameTime)
    {
        if (Input.GamePads[(int)PlayerIndex.One].IsButtonDown(Buttons.Back) || Input.Keyboard.IsKeyDown(Keys.Escape))
            Exit();
        _Prota.Update(gameTime);
        CheckKeyboardInput();
        CheckGamePadInput();
        UpdateJump(gameTime);
        UpdateFall(gameTime);
        ConstrainCharacterToWorld();
        UpdateCamera();

        base.Update(gameTime);
    }

    private void ConstrainCharacterToWorld()
    {
        _ProtaPosition.X = MathHelper.Clamp(
            _ProtaPosition.X,
            0,
            Math.Max(0, _roomBounds.Width - _Prota.Width));
        _ProtaPosition.Y = MathHelper.Clamp(
            _ProtaPosition.Y,
            0,
            Math.Max(0, _roomBounds.Height - _Prota.Height));
    }

    private Vector2 FindPositionOnTile(int tileId, Vector2 preferredPosition)
    {
        Vector2 nearestPosition = Vector2.Zero;
        float nearestDistance = float.PositiveInfinity;
        bool foundPosition = false;

        for (int row = 0; row < _tilemap.Rows; row++)
        {
            for (int column = 0; column < _tilemap.Columns; column++)
            {
                Vector2 candidate = new Vector2(
                    column * _tilemap.TileWidth,
                    row * _tilemap.TileHeight);

                if (_tilemap.GetTileId(column, row) != tileId ||
                    candidate.X + _Prota.Width > _roomBounds.Width ||
                    candidate.Y + _Prota.Height > _roomBounds.Height ||
                    IsCollidingWithSolidTile(candidate))
                {
                    continue;
                }

                float distance = Vector2.DistanceSquared(candidate, preferredPosition);
                if (distance < nearestDistance)
                {
                    nearestPosition = candidate;
                    nearestDistance = distance;
                    foundPosition = true;
                }
            }
        }

        if (!foundPosition)
        {
            throw new InvalidOperationException($"The tilemap has no available spawn cell with tile {tileId}.");
        }

        return nearestPosition;
    }

    private void MoveCharacter(Vector2 movement)
    {
        MoveCharacterAlongAxis(movement.X, horizontal: true);
        MoveCharacterAlongAxis(movement.Y, horizontal: false);
    }

    private void MoveCharacterAlongAxis(float movement, bool horizontal)
    {
        if (movement == 0)
        {
            return;
        }

        Vector2 candidate = _ProtaPosition;
        if (horizontal)
        {
            candidate.X += movement;
        }
        else
        {
            candidate.Y += movement;
        }

        if (!IsCollidingWithSolidTile(candidate))
        {
            _ProtaPosition = candidate;
            if (_hasJumpLanding && !HasSolidTileAtLanding(candidate, _jumpLandingY))
            {
                _hasJumpLanding = false;
            }

            return;
        }

        if (_jumpHeight > 0 && TryClimbOntoTile(candidate))
        {
            return;
        }

        float allowedMovement = GetAllowedMovement(movement, horizontal);
        if (horizontal)
        {
            _ProtaPosition.X += allowedMovement;
        }
        else
        {
            _ProtaPosition.Y += allowedMovement;
        }
    }

    private bool TryClimbOntoTile(Vector2 candidate)
    {
        Rectangle candidateBounds = GetCharacterCollisionBounds(candidate);
        int firstColumn = Math.Max(
            0,
            (int)Math.Floor(candidateBounds.Left / _tilemap.TileWidth));
        int lastColumn = Math.Min(
            _tilemap.Columns - 1,
            (int)Math.Floor((candidateBounds.Right - 1) / _tilemap.TileWidth));

        for (int row = 0; row < _tilemap.Rows; row++)
        {
            for (int column = firstColumn; column <= lastColumn; column++)
            {
                if (!IsSolidTile(_tilemap.GetTileId(column, row)))
                {
                    continue;
                }

                float landingY = row * _tilemap.TileHeight -
                    _ProtaCollisionBounds.Bottom * _Prota.Scale.Y;
                float requiredHeight = candidate.Y - landingY;
                if (requiredHeight < 0 || requiredHeight > _jumpHeight)
                {
                    continue;
                }

                candidate.Y = landingY;
                if (IsCollidingWithSolidTile(candidate))
                {
                    continue;
                }

                _ProtaPosition = candidate;
                _jumpLandingY = landingY;
                _hasJumpLanding = true;
                return true;
            }
        }

        return false;
    }

    private bool HasSolidTileAtLanding(Vector2 position, float landingY)
    {
        int row = (int)Math.Floor(
            (landingY + _ProtaCollisionBounds.Bottom * _Prota.Scale.Y) / _tilemap.TileHeight);
        if (row < 0 || row >= _tilemap.Rows)
        {
            return false;
        }

        Rectangle bounds = GetCharacterCollisionBounds(position);
        int firstColumn = Math.Max(
            0,
            (int)Math.Floor(bounds.Left / _tilemap.TileWidth));
        int lastColumn = Math.Min(
            _tilemap.Columns - 1,
            (int)Math.Floor((bounds.Right - 1) / _tilemap.TileWidth));

        for (int column = firstColumn; column <= lastColumn; column++)
        {
            if (IsSolidTile(_tilemap.GetTileId(column, row)))
            {
                return true;
            }
        }

        return false;
    }

    private float GetAllowedMovement(float movement, bool horizontal)
    {
        if (movement == 0)
        {
            return 0;
        }

        Vector2 candidate = _ProtaPosition;
        if (horizontal)
        {
            candidate.X += movement;
        }
        else
        {
            candidate.Y += movement;
        }

        if (!IsCollidingWithSolidTile(candidate))
        {
            return movement;
        }

        float direction = Math.Sign(movement);
        float safeDistance = 0;
        float collidingDistance = Math.Abs(movement);

        for (int i = 0; i < 24; i++)
        {
            float distance = (safeDistance + collidingDistance) * 0.5f;
            candidate = _ProtaPosition;
            if (horizontal)
            {
                candidate.X += direction * distance;
            }
            else
            {
                candidate.Y += direction * distance;
            }

            if (IsCollidingWithSolidTile(candidate))
            {
                collidingDistance = distance;
            }
            else
            {
                safeDistance = distance;
            }
        }

        return direction * safeDistance;
    }

    private bool IsCollidingWithSolidTile(Vector2 position)
    {
        Rectangle characterBounds = GetCharacterCollisionBounds(position);

        int firstColumn = Math.Max(
            0,
            (int)Math.Floor(characterBounds.Left / _tilemap.TileWidth));
        int lastColumn = Math.Min(
            _tilemap.Columns - 1,
            (int)Math.Floor((characterBounds.Right - 1) / _tilemap.TileWidth));
        int firstRow = Math.Max(
            0,
            (int)Math.Floor(characterBounds.Top / _tilemap.TileHeight));
        int lastRow = Math.Min(
            _tilemap.Rows - 1,
            (int)Math.Floor((characterBounds.Bottom - 1) / _tilemap.TileHeight));

        for (int row = firstRow; row <= lastRow; row++)
        {
            for (int column = firstColumn; column <= lastColumn; column++)
            {
                if (IsSolidTile(_tilemap.GetTileId(column, row)))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private Rectangle GetCharacterCollisionBounds(Vector2 position)
    {
        float leftEdge = position.X + _ProtaCollisionBounds.Left * _Prota.Scale.X;
        float topEdge = position.Y + _ProtaCollisionBounds.Top * _Prota.Scale.Y;
        float rightEdge = position.X + _ProtaCollisionBounds.Right * _Prota.Scale.X;
        float bottomEdge = position.Y + _ProtaCollisionBounds.Bottom * _Prota.Scale.Y;
        int left = (int)Math.Floor(leftEdge);
        int top = (int)Math.Floor(topEdge);
        int right = (int)Math.Ceiling(rightEdge);
        int bottom = (int)Math.Ceiling(bottomEdge);

        return new Rectangle(left, top, right - left, bottom - top);
    }

    private bool IsStandingOnSolidTile()
    {
        Rectangle characterBounds = GetCharacterCollisionBounds(_ProtaPosition);
        int row = (int)Math.Floor(characterBounds.Bottom / _tilemap.TileHeight);
        if (row < 0 || row >= _tilemap.Rows)
        {
            return false;
        }

        int firstColumn = Math.Max(
            0,
            (int)Math.Floor(characterBounds.Left / _tilemap.TileWidth));
        int lastColumn = Math.Min(
            _tilemap.Columns - 1,
            (int)Math.Floor((characterBounds.Right - 1) / _tilemap.TileWidth));

        for (int column = firstColumn; column <= lastColumn; column++)
        {
            if (IsSolidTile(_tilemap.GetTileId(column, row)))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsSolidTile(int tileId)
    {
        return tileId >= 0 && tileId <= 9;
    }

    private void UpdateFall(GameTime gameTime)
    {
        if (_jumpHeight > 0 || _jumpVelocity != 0)
        {
            _fallVelocity = 0;
            return;
        }

        if (IsStandingOnSolidTile())
        {
            _fallVelocity = 0;
            return;
        }

        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _fallVelocity = Math.Min(_fallVelocity + FALL_GRAVITY * elapsedSeconds, MAX_FALL_SPEED);
        float remainingDistance = _fallVelocity * elapsedSeconds;
        float maxStep = _tilemap.TileHeight * 0.5f;

        while (remainingDistance > 0)
        {
            float step = Math.Min(remainingDistance, maxStep);
            float allowedMovement = GetAllowedMovement(step, horizontal: false);
            _ProtaPosition.Y += allowedMovement;

            if (allowedMovement < step)
            {
                _fallVelocity = 0;
                return;
            }

            remainingDistance -= step;
        }
    }

    private void UpdateCamera()
    {
        if (_tilemap == null)
        {
            return;
        }

        int screenWidth = Core.Graphics.PreferredBackBufferWidth;
        int screenHeight = Core.Graphics.PreferredBackBufferHeight;

        Vector2 characterCenter = _ProtaPosition + new Vector2(_Prota.Width * 0.5f, _Prota.Height * 0.5f);
        _cameraPosition = characterCenter - new Vector2(screenWidth * 0.5f, screenHeight * 0.5f);

        float maxCameraX = Math.Max(0, _roomBounds.Width - screenWidth);
        float maxCameraY = Math.Max(0, _roomBounds.Height - screenHeight);
        _cameraPosition.X = MathHelper.Clamp(_cameraPosition.X, 0, maxCameraX);
        _cameraPosition.Y = MathHelper.Clamp(_cameraPosition.Y, 0, maxCameraY);
    }

    private void CheckKeyboardInput()
    {
        float speed = MOVEMENT_SPEED;
        Vector2 movement = Vector2.Zero;
        if (Input.Keyboard.WasKeyJustPressed(Keys.Space) &&
            _jumpHeight == 0 &&
            IsStandingOnSolidTile())
        {
            _jumpVelocity = JUMP_INITIAL_VELOCITY;
        }

        // The Up key moves the character up on the screen.
        if (Input.Keyboard.IsKeyDown(Keys.Up))
        {
            movement.Y -= speed;
        }

        // if the S or Down keys are down, move the slime down on the screen.
        if (Input.Keyboard.IsKeyDown(Keys.Down))
        {
            movement.Y += speed;
        }

        // If the A or Left keys are down, move the slime left on the screen.
        if (Input.Keyboard.IsKeyDown(Keys.A) || Input.Keyboard.IsKeyDown(Keys.Left))
        {
            movement.X -= speed;
        }

        // If the D or Right keys are down, move the slime right on the screen.
        if (Input.Keyboard.IsKeyDown(Keys.D) || Input.Keyboard.IsKeyDown(Keys.Right))
        {
            movement.X += speed;
        }

        MoveCharacter(movement);
    }

    private void UpdateJump(GameTime gameTime)
    {
        if (_jumpVelocity == 0 && _jumpHeight == 0)
        {
            return;
        }

        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _jumpHeight += _jumpVelocity * elapsedSeconds;
        _jumpVelocity -= JUMP_GRAVITY * elapsedSeconds;

        if (_hasJumpLanding && _jumpVelocity < 0)
        {
            float requiredHeight = _ProtaPosition.Y - _jumpLandingY;
            if (requiredHeight >= 0 &&
                _jumpHeight <= requiredHeight &&
                HasSolidTileAtLanding(_ProtaPosition, _jumpLandingY))
            {
                _ProtaPosition.Y = _jumpLandingY;
                _jumpHeight = 0;
                _jumpVelocity = 0;
                _fallVelocity = 0;
                _hasJumpLanding = false;
                return;
            }

            if (!HasSolidTileAtLanding(_ProtaPosition, _jumpLandingY))
            {
                _hasJumpLanding = false;
            }
        }

        if (_jumpHeight <= 0)
        {
            _jumpHeight = 0;
            _jumpVelocity = 0;
            _fallVelocity = 0;
            _hasJumpLanding = false;
        }
    }

    private void CheckGamePadInput()
    {
        GamePadInfo gamePadOne = Input.GamePads[(int)PlayerIndex.One];
        // If the A button is held down, the movement speed increases by 1.5
        // and the gamepad vibrates as feedback to the player.
        float speed = MOVEMENT_SPEED;
        if (gamePadOne.IsButtonDown(Buttons.A))
        {
            speed *= 1.5f;
            gamePadOne.SetVibration(1.0f, TimeSpan.FromSeconds(1));
        }
        else
        {
            gamePadOne.StopVibration();
        }

        // Check thumbstick first since it has priority over which gamepad input
        // is movement.  It has priority since the thumbstick values provide a
        // more granular analog value that can be used for movement.
        Vector2 movement = Vector2.Zero;
        if (gamePadOne.LeftThumbStick != Vector2.Zero)
        {
            movement.X += gamePadOne.LeftThumbStick.X * speed;
            movement.Y -= gamePadOne.LeftThumbStick.Y * speed;
        }
        else
        {
            // If DPadUp is down, move the slime up on the screen.
            if (gamePadOne.IsButtonDown(Buttons.DPadUp))
            {
                movement.Y -= speed;
            }

            // If DPadDown is down, move the slime down on the screen.
            if (gamePadOne.IsButtonDown(Buttons.DPadDown))
            {
                movement.Y += speed;
            }

            // If DPapLeft is down, move the slime left on the screen.
            if (gamePadOne.IsButtonDown(Buttons.DPadLeft))
            {
                movement.X -= speed;
            }

            // If DPadRight is down, move the slime right on the screen.
            if (gamePadOne.IsButtonDown(Buttons.DPadRight))
            {
                movement.X += speed;
            }
        }

        MoveCharacter(movement);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        Matrix cameraTransform = Matrix.CreateTranslation(-_cameraPosition.X, -_cameraPosition.Y, 0);
        SpriteBatch.Begin(
            samplerState: SamplerState.PointClamp,
            transformMatrix: cameraTransform);
        _tilemap.Draw(SpriteBatch);


        _Prota.Draw(SpriteBatch, _ProtaPosition - new Vector2(0, _jumpHeight));

        SpriteBatch.End();

        base.Draw(gameTime);
    }
}

