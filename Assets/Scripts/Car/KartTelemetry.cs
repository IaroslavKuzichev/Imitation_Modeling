using Plane;
using UnityEngine;

namespace Car
{
    public sealed class KartTelemetry : MonoBehaviour
    {
        [SerializeField] private KartController _kart;

        private void OnGUI()
        {
            WheelState[] w = _kart.Wheels;
            float rearFx = w[KartController.RearLeft].Fx + w[KartController.RearRight].Fx;
            float frontFy = w[KartController.FrontLeft].Fy + w[KartController.FrontRight].Fy;
            float speed = _kart.ForwardSpeed;
            KartEngine engine = _kart.Engine;

            HudDrawer.Draw(
                $"Скорость: {speed:0.0} м/с ({speed * 3.6f:0} км/ч)\n" +
                $"RPM: {engine.CurrentRpm:0} / {engine.MaxRpm:0}   Момент: {_kart.EngineTorque:0} Н·м\n" +
                $"Fx задней оси: {rearFx:0} Н   Fy передней оси: {frontFy:0} Н\n" +
                $"v_lat колёс (FL FR RL RR): {w[0].VLat:0.0}  {w[1].VLat:0.0}  {w[2].VLat:0.0}  {w[3].VLat:0.0} м/с\n" +
                $"Ручник: {(_kart.HandbrakeActive ? "<b>ВКЛ</b>" : "выкл")}");
        }
    }
}