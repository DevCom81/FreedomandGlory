using System.Collections;
using System.Collections.Generic;
using Stat;
using UnityEngine;
using UnityEngine.UI;

namespace Managers
{
    public class MinimapManager : Manager<MinimapManager>
    {
        [Header("Minimap Objects")]
        [SerializeField] private RectTransform _minimapTransform;
        [SerializeField] private GameObject _playerIcon;
        [SerializeField] private GameObject _enemyIcon;

        [Header("Ships Stats")]
        [SerializeField] private ShipStat _playerShip;
        [SerializeField] private float _distance;
        private ShipStat _enemyShip;

        private Vector3 _downLeftCornerPosition;
        private float _widthUnit;
        private float _heightUnit;

        public ShipStat EnemyShip { get => _enemyShip; set => _enemyShip = value; }
        public float Distance { get => _distance; set => _distance = value; }

        protected override void StartInitialize()
        {
            base.StartInitialize();

            // Setup the minmap as a 100x100 grid
            float width = _minimapTransform.rect.width;
            float height = _minimapTransform.rect.height;
            _downLeftCornerPosition = new Vector3(_minimapTransform.position.x - width / 2, _minimapTransform.position.y - height / 2);

            _widthUnit = width / 100;
            _heightUnit = height / 100;

            //Move the boat to their starting positions
            //MoveBoatTo(_playerIcon, _playerShip.Position.x, _playerShip.Position.y);
            //MoveBoatTo(_enemyIcon, EnemyShip.Position.x, EnemyShip.Position.y);

        }

        private void Update()
        {/*

            // Update rotation
            _playerIcon.transform.rotation = Quaternion.Euler(0, 0, _playerShip.ZRotation);
            _enemyIcon.transform.rotation = Quaternion.Euler(0, 0, EnemyShip.ZRotation);

            // Compute direction
            Vector3 playerDir = _playerIcon.transform.up * Time.deltaTime * _playerShip.Speed;
            Vector3 ennemiDir = _enemyIcon.transform.up * Time.deltaTime * EnemyShip.Speed;

            // The camera follows the player boat so we calculate the enemy movement from the pov of the player
            EnemyShip.Position += ennemiDir - playerDir;
            MoveBoatTo(_enemyIcon, EnemyShip.Position.x, EnemyShip.Position.y);

            // Update the distance between ships used to calculate precision
            Distance = Vector3.Distance(_playerIcon.transform.position, _enemyIcon.transform.position);*/

        }

        private void MoveBoatTo(GameObject boat, float x, float y)
        {
            if (x > 95)
                x = 95;
            else if (x < 5)
                x = 5;

            if (y > 95)
                y = 95;
            else if (y < 5)
                y = 5;

            boat.transform.position = new Vector3(_downLeftCornerPosition.x + x * _widthUnit, _downLeftCornerPosition.y + y * _heightUnit);
        }
    }
}
