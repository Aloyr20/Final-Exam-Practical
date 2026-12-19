# Final Exam: Space Invaders 

References:
https://www.pngall.com/space-invaders-png/download/114457/
https://www.pngkit.com/bigpic/u2w7e6t4r5e6a9r5/


## Base Creation

I created a basic implementation of space invaders that has player movement, enemy movement, player shooting and utilizes a singleton for enemy formation and a factory for enemy bonus score/points and attempted to create object pooling with the bullet spawning.

<img width="884" height="501" alt="{FD2C9675-EBED-40A1-8351-5ABF513CE96D}" src="https://github.com/user-attachments/assets/6886726e-7334-40c0-aaf2-0b486be40e23" />

## Object Pooling

I attempted to utilize object polling for the bullets since the player is able to shoot multiple at a time and by the player shooting bullets in fast concession at the moment it can lead to performance fall off and lag. I was unable to get the full system working for this however I was still able to make it where the bullet is deleted overtime. 
