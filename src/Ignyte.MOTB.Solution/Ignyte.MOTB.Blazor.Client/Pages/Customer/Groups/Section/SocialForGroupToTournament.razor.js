export function setScrollPosition() {
    setTimeout(setScrollPositionToBottom, 1000)
}

export function setScrollPositionToBottom() {
    var divContainer = $('.individual-group-table-total-section.motb-message-grid-container');
    var divContainerHeight = divContainer.height()
    var tableContainer = $('.quickgrid.table.individual-group-table.motb-message-grid');
    var tableContainerHeight = tableContainer.height()
    var scrollOffset = 0.2 * tableContainerHeight

    var divMessageContainer = $('#innerMessageDiv');
    var divMessageContainerHeight = divMessageContainer.height()
    var divMessageContainerHeightNew = divMessageContainerHeight + scrollOffset
    divMessageContainer.css("height", divMessageContainerHeightNew);

    var scrollHeight = divMessageContainerHeightNew + scrollOffset
    divContainer.scrollTop(scrollHeight)
}
