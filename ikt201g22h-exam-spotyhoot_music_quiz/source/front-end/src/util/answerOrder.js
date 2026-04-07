/**
 * 
 * Function returns an array with numbers from
 * 0 to size - 1 in random order.
 * 
 * @param {int} size the size of the array
 */
export default function getRandomArray(size){
    // Initilaize array
    const arr = [];

    // Add numbers to the array
    for(let i = 0; i < size; i++){

        // Get a random number
        let j = Math.floor(Math.random() * size);

        //Check that the number was not already pulled
        while(arr.includes(j)){

            // Pull again
            j = Math.floor(Math.random() * size);
        }
        arr.push(j);
    }

    return arr;
}