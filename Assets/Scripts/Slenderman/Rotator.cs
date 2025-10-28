using UnityEngine;

namespace Slenderman
{
    public class Rotator : MonoBehaviour
    {
        [SerializeField] private GameObject target;

        void Update()
        {
            if (target == null) return;

            // Направление к цели (без изменения высоты)
            Vector3 direction = target.transform.position - transform.position;
            direction.y = 0; // Убираем разницу по высоте

            if (direction != Vector3.zero) // Если цель не в той же позиции, что и объект
            {
                // Рассчитываем поворот объекта, направленный к цели
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                // Применяем только поворот по оси Y, не изменяя позицию
                transform.rotation = targetRotation;
            }
        }
    }
}
