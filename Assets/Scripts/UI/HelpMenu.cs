using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/*
    File name: HelpMenu.cs
    Summary: Manages the help menu in the main menu and the game scene
    Creation Date: 15/11/2026
    Last Modified: 20/12/2026
*/
public class HelpMenu : MonoBehaviour
{
    public Texture[] m_pages;
    public float m_moveSpeed = 125.0f;
    int m_pageNumber = 0;
    bool m_move;
    RawImage m_image;
    RectTransform m_rectTransform;
    Vector3 m_onScreenPosition = Vector3.zero;
    Vector3 m_targetPosition = Vector3.zero;
    Vector2 m_rightAnchor;

    //TEMP
    public RectTransform TEST;
    public void OK()
    {
        // have the position of the help menu be relative to the left of the screen
        m_rectTransform.anchorMin = Vector2.up * m_rightAnchor;
        m_rectTransform.anchorMax = Vector2.up * m_rightAnchor;

        // set the target position to be half its width further left of the edge of the screen so it is just off screen
        //m_targetPosition = Vector3.left * m_rectTransform.rect.width * 0.5f;

        // TEMP - find this position correctly
        TEST.anchorMin = Vector2.up * m_rightAnchor;
        TEST.anchorMax = Vector2.up * m_rightAnchor;
        TEST.anchoredPosition = Vector3.left * m_rectTransform.rect.width * 0.5f;
        m_targetPosition = TEST.position;

        // store that the help menu needs to move to its new position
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
        // show the help menu
        gameObject.SetActive(true);

        // set the image to the first page
        m_pageNumber = 0;
        m_image.texture = m_pages[m_pageNumber];

        // set the help menu to be half its width further right of the edge of the screen so it is just off screen
        m_rectTransform.anchoredPosition = Vector3.right * m_rectTransform.rect.width * 0.5f;

        // store that the help menu needs to move to its new position
        m_move = true;
        // set the target position to be the on screen position
        m_targetPosition = m_onScreenPosition;
    }

    void Awake()
    {
        // store the values for the rect transform anchor to be set at the middle right edge of the screen
        m_rightAnchor = new Vector2(1.0f, 0.5f);

        // get the rect transform component of this game object
        m_rectTransform = GetComponent<RectTransform>();

        // get the raw image component of this game object
        m_image = GetComponent<RawImage>();

        // have the position of the help menu be relative to the right of the screen
        m_rectTransform.anchorMin = m_rightAnchor;
        m_rectTransform.anchorMax = m_rightAnchor;

        // store the current anchored position as the on screen position
        m_onScreenPosition = m_rectTransform.anchoredPosition;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // if the help menu should be moved
        if (m_move)
        {
            // move the help menu left at a speed determined by the move speed
            m_rectTransform.position += Vector3.left * Time.unscaledDeltaTime * m_moveSpeed;
            // if the target position has been reached
            if (m_rectTransform.position.x <= m_targetPosition.x)
            {
                // set the help menu to be exactly at the target position
                //m_rectTransform.position = m_targetPosition;
                // TEMP

                // store that the help menu no longer needs to move
                m_move = false;

                // if the help menu has moved at least half its width past the left screen edge
                if (m_rectTransform.anchoredPosition.x <= -m_rectTransform.rect.width * 0.5f)
                {
                    // set the help menu to be inactive
                    //gameObject.SetActive(false);
                    // TEMP
                    print("A");
                }
            }
            // TEMP
            //print("A: " + m_rectTransform.anchoredPosition + " | P: " + m_rectTransform.position + " | T:" + m_targetPosition);
        }
    }
}
