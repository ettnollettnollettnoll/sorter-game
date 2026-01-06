# SorterGame
     _________              __                  
    /   _____/ ____________/  |_  ___________   
    \_____  \ /  _ \_  __ \   __\/ __ \_  __ \  
    /        (  <_> )  | \/|  | \  ___/|  | \/  
    /_______  /\____/|__|   |__|  \___  >__|     
            \/                        \/         
      ________                                   
     /  _____/_____    _____   ____              
    /   \  ___\__  \  /     \_/ __ \             
    \    \_\  \/ __ \|  Y Y  \  ___/             
     \______  (____  /__|_|  /\___  >            
            \/     \/      \/     \/      
  
A simple game created for a school assignment over a decade ago, back when XNA was still a thing.

## INSTRUCTIONS

The goal of the game is to move the carts so that the books falling from the conveyor belt end up in the correct cart. Each cart is labeled with a classification code according to DDC, and each book belongs in a specific cart. At the top center of the screen, a catalog card displays the bibliographic information for the current book. At most, the card shows the book’s DDC code, author, title, subject, and SAB code. As the player earns more points, the amount of bibliographic data shown on the catalog card decreases, and the speed of the books increases accordingly.  
  
In the top-right corner of the screen, the current score and number of extra lives are displayed. Each correctly sorted book awards 10 points. When playing with a keyboard, the carts are controlled using the left and right arrow keys. Press ENTER to start the game and ESC to quit. An Xbox 360 controller can also be used. In that case, the carts are controlled using the left or right thumbstick, or the D-pad. The game is started using any of the buttons A, B, X, Y, or Start, and exited using the Back button.

## BACKGROUND

The game is an example of “edutainment,” and in keeping with the spirit of educational games, the entertaining elements have been kept to an absolute minimum.  
  
Both the ideas behind the game and its implementation are intentionally very simple. In libraries, books are usually organized according to a classification system. In Sweden, the SAB system (Classification System for Swedish Libraries) was previously predominant, while internationally the most widely used system has been DDC (Dewey Decimal Classification). In addition, there are many other systems, both general ones such as UDC (Universal Decimal Classification) and specialized systems such as NLM Classification (National Library of Medicine Classification).  
  
In 2008, the National Library of Sweden decided to transition from SAB to DDC, and since 2011 the Swedish national bibliography has been classified using DDC. Research libraries in Sweden have largely followed the National Library’s lead. However, the adoption of DDC as a classification system does not automatically mean that librarians and patrons gain knowledge of it. This is where the game comes in, allowing players to test their knowledge of DDC and possibly pick up a few new things along the way.  
  
The game simulates a book return machine (standard equipment in all larger libraries). Books move along a conveyor belt and fall off at the end into one of ten carts labeled with DDC codes. The player’s task is to ensure that each book ends up in the correct cart.
