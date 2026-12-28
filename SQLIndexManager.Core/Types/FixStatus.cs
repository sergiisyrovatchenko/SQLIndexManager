namespace SQLIndexManager {

  // Where an index is while indexes are fixed
  public enum FixStatus {
    None = 0,
    Waiting = 1,
    Running = 2,
    Done = 3,
    Failed = 4,
    Stopped = 5 // Not done: the work was stopped or the server was lost meanwhile
  }

}
