export const getWindowSlice = <T,>(data: T[], startIndex: number, windowSize: number): T[] => {
  return data.slice(startIndex, startIndex + windowSize);
};

export const getMaxStartIndex = (totalLength: number, windowSize: number): number => {
  return Math.max(0, totalLength - windowSize);
};
