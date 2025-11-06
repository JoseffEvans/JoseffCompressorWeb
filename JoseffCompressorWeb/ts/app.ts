import { GetUriResponse } from "./GetUriResponse";
import { QueueItem } from "./QueueItem";
import { TrimRequest } from "./TrimRequest";

var currentFilePath: string;

var videoSource = document.getElementById("videoSource") as HTMLSourceElement;
var video = videoSource.parentElement as HTMLVideoElement;

video.addEventListener('loadedmetadata', () => {
    console.log(`Vid length ${video.duration}`)

    fromRange.max = `${video.duration}`;
    fromRange.value = `0`;
    toRange.max = `${video.duration}`;
    toRange.value = `${video.duration}`;

    updateSelectedTimes();
});

var fileUriInput = document.getElementById("fileUri") as HTMLInputElement
fileUriInput.addEventListener("change", updateVideo);

var nextButton = document.getElementById("next") as HTMLButtonElement;
nextButton.addEventListener("click", next);

var prevButton = document.getElementById("prev") as HTMLButtonElement; 
prevButton.addEventListener("click", prev);

var queueDiv = document.getElementById("queue") as HTMLDivElement;

var bitrateInput = document.getElementById("bitrateInput") as HTMLInputElement
var bitrateSlider = document.getElementById("bitrateSlider") as HTMLInputElement

bitrateSlider.addEventListener("input", () => {
    bitrateInput.value = bitrateSlider.value;
});

bitrateInput.addEventListener("input", () => {
    bitrateSlider.value = bitrateInput.value;
});

bitrateInput.value = "2";

var fromRange = document.getElementById('fromRange') as HTMLInputElement;
var toRange = document.getElementById('toRange') as HTMLInputElement;

fromRange.addEventListener("input", () => {
    updateSelectedTimes();
});

toRange.addEventListener("input", () => {
    updateSelectedTimes();
});

var selectedTimes = document.getElementById('selectedTimes') as HTMLDivElement;

setInterval(getQueue, 1000);

function doThing(){
    var app = document.getElementById("app");
    app!.innerText = "hello world 2";
}   

function updateVideo(){
    currentFilePath = fileUriInput.value.replace(/^"|"$/g, '');

    console.log(`Updating video to URI: ${currentFilePath}`)
    
    videoSource.src = `/api/video?path=${encodeURIComponent(currentFilePath)}`;
    video.load();
    video.play();
}

async function next(){
    const response: GetUriResponse = await (await fetch(
        `/api/getNext?currentFile=${encodeURIComponent(currentFilePath)}`
    )).json();

    if(response.newUri){
        fileUriInput.value = response.uri;
        updateVideo();
    }
}

async function prev() {
    const response: GetUriResponse = await ( await fetch(
        `api/getPrev?currentFile=${encodeURIComponent(currentFilePath)}`
    )).json();

    if(response.newUri){
        fileUriInput.value = response.uri;
        updateVideo();
    }
}

async function getQueue() {
    const response: QueueItem[] = await (await fetch(`api/getQueue`)).json();
    renderQueue(response);
}

async function sendTrimRequest(){
    var response = await ( await fetch(
        'api/addQueue', {
            method: "POST",
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                filePath: currentFilePath,
                outName: "", // TODO Implement,
                bitRateMB: Number(bitrateInput.value),
                fromSeconds: Math.floor(Number(fromRange.value)),
                toSeconds: Math.floor(Number(toRange.value)),
                widthPx: -1 // TODO implement
            } as TrimRequest)
        }
    )).json();
}

function renderQueue(queue: QueueItem[]) {
    queueDiv.innerHTML = queue.map(q => `
        <div class="queue-item">
            ${q.outName}
            ${q.from} - ${q.to}
        </div>
    `).join("\n");
}

function formatTime(seconds: number) : string{
    var mins = Math.floor(seconds / 60);
    var secs = Math.floor(seconds % 60);

    return `${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
}

function updateSelectedTimes(){
    selectedTimes.innerText = `${formatTime(Number(fromRange.value))}-${formatTime(Number(toRange.value))}`;
}



doThing();
