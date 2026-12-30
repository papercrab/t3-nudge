-- The parts of T3's database the app reads, with one request of every kind T3 can raise.
create table orchestration_v2_projection_threads (thread_id, title, deleted_at, archived_at);
create table orchestration_v2_projection_runtime_requests (
  runtime_request_id, thread_id, node_id, kind, status, created_at, payload_json
);
create table orchestration_v2_projection_turn_items (
  turn_item_id, thread_id, node_id, type, status, updated_at, payload_json, run_id
);
create table orchestration_v2_projection_runs (run_id, thread_id, status, requested_at);
create table orchestration_v2_projection_messages (message_id, thread_id, role, updated_at, payload_json);
insert into orchestration_v2_projection_threads values
  ('t1', 'Sample project', null, null), ('t2', 'Archived project', null, '2026-01-01'),
  ('t3', 'User wrote again', null, null), ('t4', 'Later run finished', null, null);
insert into orchestration_v2_projection_runs values
  ('run1', 't1', 'running', 1), ('run0', 't1', 'completed', 0), ('run4', 't4', 'completed', 30);
insert into orchestration_v2_projection_messages values
  ('m1', 't1', 'user', 1, '{"createdBy":"user"}'),
  ('m2', 't1', 'user', 40, '{"createdBy":"agent"}'),
  ('m3', 't3', 'user', 40, '{"createdBy":"user"}');
insert into orchestration_v2_projection_runtime_requests values
  ('r1', 't1', 'n1', 'command', 'pending', 1, '{"responseCapability":{"type":"live"}}'),
  ('r2', 't1', 'n2', 'user_input', 'pending', 2, '{}'),
  ('r3', 't1', 'n3', 'file-change', 'pending', 3, '{"responseCapability":{"type":"live"}}'),
  ('r4', 't1', 'n4', 'file-read', 'pending', 4, '{"responseCapability":{"type":"live"}}'),
  ('r5', 't1', 'n5', 'mcp-elicitation', 'pending', 5, '{"responseCapability":{"type":"live"}}'),
  ('r6', 't1', 'n6', 'mcp-elicitation', 'pending', 6, '{"responseCapability":{"type":"live"}}'),
  ('r7', 't1', 'n7', 'permission', 'pending', 7, '{"responseCapability":{"type":"live"}}'),
  ('r8', 't1', 'n8', 'command', 'pending', 8, '{"responseCapability":{"type":"live"}}'),
  ('r9', 't1', 'n18', 'command', 'pending', 9, '{"responseCapability":{"type":"not_resumable"}}'),
  ('ra', 't1', 'n19', 'command', 'pending', 10, '{"responseCapability":{"type":"live"}}'),
  ('rb', 't1', 'n20', 'command', 'pending', 11, '{"responseCapability":{"type":"live"}}'),
  ('rc', 't1', 'n21', 'command', 'pending', 12, '{"responseCapability":{"type":"live"}}'),
  ('rd', 't1', 'n22', 'command', 'pending', 13, '{"responseCapability":{"type":"live"}}'),
  ('x1', 't1', 'n9', 'command', 'resolved', 9, '{}'),
  ('x2', 't1', 'n9', 'auth_refresh', 'pending', 9, '{}'),
  ('x3', 't1', 'n9', 'dynamic_tool_call', 'pending', 9, '{}'),
  ('x4', 't2', 'n9', 'command', 'pending', 9, '{}');
insert into orchestration_v2_projection_turn_items
  (turn_item_id, thread_id, node_id, type, status, updated_at, payload_json) values
  ('i1', 't1', 'n1', 'approval_request', 'waiting', 1,
   '{"requestId":"r1","requestKind":"command","prompt":"npm test"}'),
  ('i2', 't1', 'n2', 'user_input_request', 'waiting', 2,
   '{"requestId":"r2","questions":[{"header":"Branch","question":"Which branch should this target?","options":[{"label":"main","description":"The default branch"}]},{"header":"Name","question":"What should it be called?","options":[]}]}'),
  ('i3', 't1', 'n3', 'approval_request', 'waiting', 3,
   '{"requestId":"r3","requestKind":"file-change","prompt":"src/homepage.css","reason":"Outside the project folder"}'),
  ('i5', 't1', 'n5', 'approval_request', 'waiting', 5,
   '{"requestId":"r5","requestKind":"mcp-elicitation","appName":"Calendar","prompt":"Create an event?"}'),
  ('i6', 't1', 'n6', 'approval_request', 'waiting', 6,
   '{"requestId":"r6","requestKind":"mcp-elicitation","prompt":"Push?","pushHooks":{"branch":"main","files":[".husky/pre-push"],"commands":[]}}'),
  ('i7', 't1', 'n7', 'approval_request', 'waiting', 7,
   '{"requestId":"r7","requestKind":"permission","prompt":"Use the network"}'),
  ('i8', 't1', 'n8', 'approval_request', 'waiting', 8,
   '{"requestId":"r8","requestKind":"command","prompt":"deploy --token hunter2"}'),
  ('ir9', 't1', 'n18', 'approval_request', 'waiting', 9,
   '{"requestId":"r9","requestKind":"command","prompt":"T3 can no longer pass on an answer"}'),
  ('ira', 't1', 'n19', 'approval_request', 'waiting', 10,
   '{"requestId":"ra","requestKind":"command","prompt":"T3 offers a plain yes","options":[{"decision":"accept","label":"Approve"},{"decision":"decline","label":"Decline"}]}'),
  ('irb', 't1', 'n20', 'approval_request', 'waiting', 11,
   '{"requestId":"rb","requestKind":"command","prompt":"T3 offers no plain yes","options":[{"decision":"acceptForSession","label":"Always"}]}'),
  ('irc', 't1', 'n21', 'approval_request', 'waiting', 12,
   '{"requestId":"rc","requestKind":"command","prompt":"T3 adds a warning","options":[{"decision":"accept","label":"Approve","warning":"Careful"},{"decision":"decline","label":"Decline"}]}'),
  ('ird', 't1', 'n22', 'approval_request', 'waiting', 13,
   '{"requestId":"rd","requestKind":"command","prompt":"Hidden \u202e character"}'),
  ('c1', 't1', 'n10', 'link_request', 'waiting', 10,
   '{"title":"Link an environment","reason":"Link your Ubuntu computer.","hint":"Ubuntu","linkStatus":"pending"}'),
  ('c2', 't1', 'n11', 'secret_request', 'waiting', 11,
   '{"title":"GitHub personal access token","label":"GitHub personal access token","reason":"Private reason."}'),
  ('c3', 't1', 'n12', 'handoff_request', 'waiting', 12, '{"label":"Studio PC","handoffStatus":"pending"}'),
  ('c4', 't1', 'n13', 'feedback_request', 'waiting', 13, '{"preview":{"message":"Private report."}}'),
  ('y1', 't1', 'n14', 'link_request', 'completed', 14, '{"reason":"Already answered."}');
-- Cards the thread has moved past. T3 leaves them waiting but no longer asks.
insert into orchestration_v2_projection_turn_items values
  ('z1', 't3', 'n15', 'link_request', 'waiting', 15, '{"reason":"User wrote again."}', null),
  ('z2', 't4', 'n16', 'handoff_request', 'waiting', 16, '{"label":"Later run"}', null),
  ('z3', 't1', 'n17', 'secret_request', 'waiting', 17, '{"label":"Run is over"}', 'run0');
update orchestration_v2_projection_turn_items set run_id = 'run1' where turn_item_id = 'c2';
