using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/*
    File name: HelpScreen.cs
    Summary: Manages the help screen in the main menu and the game scene
    Creation Date: 15/11/2026
    Last Modified: 07/11/2026
*/
public class HelpScreen : MonoBehaviour
{
    public Texture[] m_pages;
    public float m_moveSpeed = 125.0f;
    int m_pageNumber = 0;
    bool m_move;
    RawImage m_image;
    Vector3 m_onScreenPosition = Vector3.zero;
    Vector3 m_targetPosition = Vector3.zero;

    // TEMP
    // int counter = 0;
    Vector3 screenPosition;
    Vector3 worldPosition;
    // Vector3 position = Vector3.zero;

    Vector3 GetHorizontalOffScreenPosition(bool a_rightOfScreen)
    {
        // start with the position at the bottom left or bottom right corner of the screen
        screenPosition = Vector3.right * ((a_rightOfScreen) ? Screen.width : 0);
        // move the position to the middle of the screen along the vertical axis
        screenPosition += Vector3.up * 0.5f * Screen.height;
        // move the image further off screen along the x axis by half of the image's width
        screenPosition += ((a_rightOfScreen) ? Vector3.right : Vector3.left) * m_image.rectTransform.rect.width * 0.5f;
        // convert the screen coordinates to world coordinates
        worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        // move the image along the y axis to match the y position of the stored onScreenPosition
        worldPosition += Vector3.up * m_onScreenPosition.y;
        // ensure the z coordinate of the position is 0
        worldPosition.z = 0;
        print(worldPosition); // TEMP
        return worldPosition;

        // TEMP
        //switch (counter)
        //{
        //    case 0:
        //        // start with the position at the bottom left or bottom right corner of the screen
        //        screenPosition = Vector3.right * ((a_rightOfScreen) ? Screen.width : 0);
        //        return Camera.main.ScreenToWorldPoint(screenPosition);
        //    case 1:
        //        // move the position to the middle of the screen along the vertical axis
        //        screenPosition += Vector3.up * 0.5f * Screen.height;
        //        return Camera.main.ScreenToWorldPoint(screenPosition);
        //    case 2:
        //        // move the image further off screen along the x axis by half of the image's width
        //        screenPosition += ((a_rightOfScreen) ? Vector3.right : Vector3.left) * m_image.rectTransform.rect.width * 0.5f;
        //        return Camera.main.ScreenToWorldPoint(screenPosition);
        //    case 3:
        //        // convert the screen coordinates to world coordinates
        //        worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        //        return worldPosition;
        //    case 4:
        //        // move the image along the y axis to match the y position of the stored onScreenPosition
        //        worldPosition += Vector3.up * m_onScreenPosition.y;
        //        return worldPosition;
        //    default:
        //        counter = -1;
        //        return m_onScreenPosition;
        //}
    }

    public void OK()
    {
        // set the target position to be the left of the screen
        m_targetPosition = GetHorizontalOffScreenPosition(false);
        // store that the help screen needs to move to its new position
        m_move = true;
    }

    public void Previous()
    {
        // decrease the page number
        --m_pageNumber;
        // if the page number is now less than 0
        if (m_pageNumber < 0)
        {
            // set the page number to the last
            m_pageNumber = m_pages.Length - 1;
        }
        // set the image to the new page
        m_image.texture = m_pages[m_pageNumber];
    }

    public void Next()
    {
        // increase the page number
        ++m_pageNumber;
        // if the page number has now surpassed the page count
        if (m_pageNumber > m_pages.Length - 1)
        {
            // set the page number to the first
            m_pageNumber = 0;
        }
        // set the image to the new page
        m_image.texture = m_pages[m_pageNumber];
    }

    public void Show()
    {
        // show the help screen
        gameObject.SetActive(true);

        // set the image to the first page
        m_pageNumber = 0;
        m_image.texture = m_pages[m_pageNumber];

        // set the position to the right of the screen
        transform.position = GetHorizontalOffScreenPosition(true);

        // store that the help screen needs to move to its new position
        m_move = true;
        // set the target position to be the on screen position
        m_targetPosition = m_onScreenPosition;
    }

    void Awake()
    {
        // get the raw image component of this game object
        m_image = GetComponent<RawImage>();

        // store the current position as the on screen position
        m_onScreenPosition = m_image.rectTransform.position;
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // TEMP
        //if (Input.GetKeyDown(KeyCode.J))
        //{
        //    print(counter);
        //    position = GetHorizontalOffScreenPosition(true);
        //    position.z = 0;
        //    m_rectTransform.position = position;
        //    ++counter;
        //}

        // if the help screen should be moved
        if (m_move)
        {
            // move the help screen left at a speed determined by the move speed
            transform.position += Vector3.left * Time.unscaledDeltaTime * m_moveSpeed;
            // if the target position has been reached
            if (transform.position.x <= m_targetPosition.x)
            {
                // set the help screen to be exactly at the target position
                transform.position = m_targetPosition;

                // store that the help screen no longer needs to move
                m_move = false;

                // if the help screen is now off screen
                if (transform.position.x >= GetHorizontalOffScreenPosition(true).x || transform.position.x <= GetHorizontalOffScreenPosition(false).x)
                {
                    // set the help screen to be inactive
                    gameObject.SetActive(false);
                }
            }
        }
    }
}
