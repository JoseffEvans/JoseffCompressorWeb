var currentFilePath;
var videoSource = document.getElementById("videoSource");
var video = videoSource.parentElement;
video.addEventListener('loadedmetadata', () => {
    console.log(`Vid length ${video.duration}`);
    fromRange.max = `${video.duration}`;
    fromRange.value = `0`;
    toRange.max = `${video.duration}`;
    toRange.value = `${video.duration}`;
    widthInput.value = String(video.videoWidth);
    setWidthMultipleText();
    updateSelectedTimes();
    updateEstimate();
});
var fileUriInput = document.getElementById("fileUri");
fileUriInput.addEventListener("change", updateVideo);
var nextButton = document.getElementById("next");
nextButton.addEventListener("click", next);
var prevButton = document.getElementById("prev");
prevButton.addEventListener("click", prev);
var queueDiv = document.getElementById("queue");
var bitrateInput = document.getElementById("bitrateInput");
var bitrateSlider = document.getElementById("bitrateSlider");
bitrateSlider.addEventListener("input", () => {
    bitrateInput.value = bitrateSlider.value;
});
bitrateInput.addEventListener("input", () => {
    bitrateSlider.value = bitrateInput.value;
});
bitrateInput.addEventListener("input", updateEstimate);
bitrateInput.value = "2";
var fromRange = document.getElementById('fromRange');
var toRange = document.getElementById('toRange');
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
var selectedTimes = document.getElementById('selectedTimes');
var widthInput = document.getElementById('widthInput');
var outNameInput = document.getElementById('outNameInput');
var execButton = document.getElementById('execButton');
execButton.addEventListener("click", sendTrimRequest);
var filesizeOutput = document.getElementById('filesizeOutput');
var width1 = document.getElementById('width1');
var width2 = document.getElementById('width2');
var width3 = document.getElementById('width3');
width1.addEventListener('click', () => setWidthDiv(1));
width2.addEventListener('click', () => setWidthDiv(2));
width3.addEventListener('click', () => setWidthDiv(4));
var slowmo1 = document.getElementById("slowmo1");
var slowmo2 = document.getElementById("slowmo2");
var slowmo4 = document.getElementById("slowmo4");
setInterval(getQueue, 1000);
function doThing() {
    var app = document.getElementById("app");
    app.innerText = "hello world 2";
}
function updateVideo() {
    currentFilePath = fileUriInput.value.replace(/^"|"$/g, '');
    console.log(`Updating video to URI: ${currentFilePath}`);
    videoSource.src = `/api/video?path=${encodeURIComponent(currentFilePath)}`;
    video.load();
    video.play();
}
async function next() {
    const response = await (await fetch(`/api/getNext?currentFile=${encodeURIComponent(currentFilePath)}`)).json();
    if (response.newUri) {
        fileUriInput.value = response.uri;
        updateVideo();
    }
}
async function prev() {
    const response = await (await fetch(`api/getPrev?currentFile=${encodeURIComponent(currentFilePath)}`)).json();
    if (response.newUri) {
        fileUriInput.value = response.uri;
        updateVideo();
    }
}
async function getQueue() {
    const response = await (await fetch(`api/getQueue`)).json();
    renderQueue(response);
}
async function sendTrimRequest() {
    var response = await (await fetch('api/addQueue', {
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
        })
    })).json();
}
function getStatusColor(status) {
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
function renderQueue(queue) {
    queueDiv.innerHTML = queue.map(q => `
        <div class="queue-item" style="color: ${getStatusColor(q.status)}">
            ${q.outName}
            ${q.from} - ${q.to}
            ${q.error}
        </div>
    `).join("\n");
}
function formatTime(seconds) {
    var mins = Math.floor(seconds / 60);
    var secs = Math.floor(seconds % 60);
    return `${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
}
function updateSelectedTimes() {
    selectedTimes.innerText = `${formatTime(Number(fromRange.value))}-${formatTime(Number(toRange.value))}`;
}
function updateEstimate() {
    var size = estimateFileSizeMb(Number(toRange.value) - Number(fromRange.value), video.videoWidth, Number(bitrateInput.value));
    filesizeOutput.innerText = `Estimate: ${size.toFixed(2)}MB`;
}
function estimateFileSizeMb(durationSeconds, width, bitrate) {
    return (((bitrate * durationSeconds) / 8) * estimateEfficiency(width)) * 1.15;
}
function estimateEfficiency(width) {
    if (width <= 1280)
        return 0.85;
    if (width <= 1920)
        return 0.90;
    if (width <= 2560)
        return 0.95;
    return 1;
}
function setWidthMultipleText() {
    width1.innerText = String(video.videoWidth);
    width2.innerText = String(video.videoWidth / 2);
    width3.innerText = String(video.videoWidth / 4);
}
function setWidthDiv(div) {
    widthInput.value = String(Math.floor(video.videoWidth / div));
    updateEstimate();
}
function getSlowmoValue() {
    const checked = document.querySelector('input[name="slowmo"]:checked');
    return parseInt(checked.value);
}
doThing();
export {};
