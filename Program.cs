//*****************************************************************************
//** 396. Rotate Function                                           leetcode **
//*****************************************************************************

int maxRotateFunction(int* nums, int numsSize) {
    int max = 0;
    int count = 0;
    int circle = 0;
    for(int i = 0; i < numsSize; i++)
    {
        circle += i * nums[i];
        count += nums[i];
    }
    max = circle;
    for(int rotation = 1; rotation < numsSize; rotation++)
    {
        circle = circle + count - numsSize * nums[numsSize - rotation];
        if(max < circle) max = circle;
    }

    return max;
    
}