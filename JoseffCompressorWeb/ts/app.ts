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

    widthInput.value = String(video.videoWidth);

    setWidthMultipleText();
    updateSelectedTimes();
    updateEstimate();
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

bitrateInput.addEventListener("input", updateEstimate);

bitrateInput.value = "2";

var fromRange = document.getElementById('fromRange') as HTMLInputElement;
var toRange = document.getElementById('toRange') as HTMLInputElement;

fromRange.addEventListener("input", () => {
    video.currentTime = Number(fromRange.value);
    updateSelectedTimes();
});

toRange.addEventListener("input", () => {
    video.currentTime = Number(toRange.value);
    updateSelectedTimes();
});

fromRange.addEventListener("input", updateEstimate);
toRange.addEventListener("input", updateEstimate);

var selectedTimes = document.getElementById('selectedTimes') as HTMLDivElement;

var widthInput = document.getElementById('widthInput') as HTMLInputElement;

var outNameInput = document.getElementById('outNameInput') as HTMLInputElement;

var execButton = document.getElementById('execButton') as HTMLButtonElement;

execButton.addEventListener("click", sendTrimRequest);

var filesizeOutput = document.getElementById('filesizeOutput') as HTMLDivElement;

var width1 = document.getElementById('width1') as HTMLButtonElement;
var width2 = document.getElementById('width2') as HTMLButtonElement;
var width3 = document.getElementById('width3') as HTMLButtonElement;

width1.addEventListener('click', () => setWidthDiv(1));
width2.addEventListener('click', () => setWidthDiv(2));
width3.addEventListener('click', () => setWidthDiv(4));

var slowmo1 = document.getElementById("slowmo1") as HTMLInputElement;
var slowmo2 = document.getElementById("slowmo2") as HTMLInputElement;
var slowmo4 = document.getElementById("slowmo4") as HTMLInputElement;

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
                outName: outNameInput.value,
                bitRateMB: Number(bitrateInput.value),
                fromSeconds: Math.floor(Number(fromRange.value)),
                toSeconds: Math.floor(Number(toRange.value)),
                widthPx: Number(widthInput.value),
                slowMotion: getSlowmoValue()
            } as TrimRequest)
        }
    )).json();
}

function getStatusColor(status: string){
    return status == 'NotStarted'
        ? 'white'
        : status == 'Started'
        ? 'yellow'
        : status == 'Complete'
        ? 'green'
        : status == 'Error'
        ? 'red'
        : 'grey';
}

function renderQueue(queue: QueueItem[]) {
    queueDiv.innerHTML = queue.map(q => `
        <div class="queue-item" style="color: ${getStatusColor(q.status)}">
            ${q.outName}
            ${q.from} - ${q.to}
            ${q.error}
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

function updateEstimate(){
    var size = estimateFileSizeMb(
        Number(toRange.value) - Number(fromRange.value),
        video.videoWidth,
        Number(bitrateInput.value)
    );

    filesizeOutput.innerText = `Estimate: ${size.toFixed(2)}MB`;
}

function estimateFileSizeMb(
    durationSeconds: number,
    width: number,
    bitrate: number
){
    return (((bitrate * durationSeconds) / 8) * estimateEfficiency(width)) * 1.15
}

function estimateEfficiency(width: number): number{
    if(width <= 1280) return 0.85;
    if(width <= 1920) return 0.90;
    if(width <= 2560) return 0.95;
    return 1;
}

function setWidthMultipleText(){
    width1.innerText = String(video.videoWidth);
    width2.innerText = String(video.videoWidth / 2);
    width3.innerText = String(video.videoWidth / 4);
}

function setWidthDiv(div: number){
    widthInput.value = String(Math.floor(video.videoWidth / div));
    updateEstimate();
}



function getSlowmoValue(): number {
    const checked = document.querySelector('input[name="slowmo"]:checked') as HTMLInputElement;
    return parseInt(checked.value);
}



doThing();
