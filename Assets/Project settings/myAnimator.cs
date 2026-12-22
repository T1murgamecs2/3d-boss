using UnityEngine;

public class myAnimator : MonoBehaviour
{
    // Ваша переменная с буквой N в имени
    public Animator myNnimator;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            // Здесь имя должно строго совпадать с 5-й строкой
            myNnimator.SetTrigger("Sigma an imation");
        }
    }
}

