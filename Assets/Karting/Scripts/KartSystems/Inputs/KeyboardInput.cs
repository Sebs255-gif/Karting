using UnityEngine;
namespace KartGame.KartSystems
{
    public class KeyboardInput : BaseInput
    {
        [Header("Teclas de control")]
        public KeyCode TeclaAcelerar = KeyCode.W;
        public KeyCode TeclaFrenar = KeyCode.S;
        public KeyCode TeclaIzquierda = KeyCode.A;
        public KeyCode TeclaDerecha = KeyCode.D;

        public override InputData GenerateInput()
        {

            // Calcula el giro: -1 izquierda, 0 neutro, 1 derecha
            float giro = 0f;
            if (Input.GetKey(TeclaIzquierda)) giro = -1f;
            if (Input.GetKey(TeclaDerecha)) giro = 1f;

            return new InputData
            {
                Accelerate = Input.GetKey(TeclaAcelerar),
                Brake = Input.GetKey(TeclaFrenar),
                TurnInput = giro
            };
        }
    }
}
