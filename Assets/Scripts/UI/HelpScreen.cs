using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/*
    File name: HelpScreen.cs
    Summary: Manages the help screen in the main menu and the game scene
    Creation Date: 15/11/2026
    Last Modified: 15/11/2026
*/
public class HelpScreen : MonoBehaviour
{
    public Texture[] m_pages;
    public float m_moveSpeed = 7500.0f;
    int m_pageNumber = 0;
    bool m_move;
    RawImage m_image;
    Vector3 m_onScreenPosition = Vector3.zero;
    Vector3 m_targetPosition = Vector3.zero;

    public void OK()
    {
        // set the target position to be the left of the screen
        m_targetPosition = m_onScreenPosition + (Vector3.left * Screen.width);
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
        transform.position = m_onScreenPosition + (Vector3.right * Screen.width);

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
        m_onScreenPosition = transform.position;
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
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
                if (transform.position.x > m_onScreenPosition.x + (Screen.width * 0.5f) || transform.position.x < m_onScreenPosition.x - (Screen.width * 0.5f))
                {
                    // set the help screen to be inactive
                    gameObject.SetActive(false);
                }
            }
        }
    }
}
