-- The parts of T3's database the app reads, with one request of every kind T3 can raise.
create table orchestration_v2_projection_threads (thread_id, title, deleted_at, archived_at);
create table orchestration_v2_projection_runtime_requests (
  runtime_request_id, thread_id, node_id, kind, status, created_at, payload_json
);
create table orchestration_v2_projection_turn_items (
  turn_item_id, thread_id, node_id, type, status, updated_at, payload_json
);
insert into orchestration_v2_projection_threads values
  ('t1', 'Sample project', null, null), ('t2', 'Archived project', null, '2026-01-01');
insert into orchestration_v2_projection_runtime_requests values
  ('r1', 't1', 'n1', 'command', 'pending', 1, '{}'),
  ('r2', 't1', 'n2', 'user_input', 'pending', 2, '{}'),
  ('r3', 't1', 'n3', 'file-change', 'pending', 3, '{}'),
  ('r4', 't1', 'n4', 'file-read', 'pending', 4, '{}'),
  ('r5', 't1', 'n5', 'mcp-elicitation', 'pending', 5, '{}'),
  ('r6', 't1', 'n6', 'mcp-elicitation', 'pending', 6, '{}'),
  ('r7', 't1', 'n7', 'permission', 'pending', 7, '{}'),
  ('r8', 't1', 'n8', 'command', 'pending', 8, '{}'),
  ('x1', 't1', 'n9', 'command', 'resolved', 9, '{}'),
  ('x2', 't1', 'n9', 'auth_refresh', 'pending', 9, '{}'),
  ('x3', 't1', 'n9', 'dynamic_tool_call', 'pending', 9, '{}'),
  ('x4', 't2', 'n9', 'command', 'pending', 9, '{}');
insert into orchestration_v2_projection_turn_items values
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
  ('c1', 't1', 'n10', 'link_request', 'waiting', 10,
   '{"title":"Link an environment","reason":"Link your Ubuntu computer.","hint":"Ubuntu","linkStatus":"pending"}'),
  ('c2', 't1', 'n11', 'secret_request', 'waiting', 11,
   '{"title":"GitHub personal access token","label":"GitHub personal access token","reason":"Private reason."}'),
  ('c3', 't1', 'n12', 'handoff_request', 'waiting', 12, '{"label":"Studio PC","handoffStatus":"pending"}'),
  ('c4', 't1', 'n13', 'feedback_request', 'waiting', 13, '{"preview":{"message":"Private report."}}'),
  ('y1', 't1', 'n14', 'link_request', 'completed', 14, '{"reason":"Already answered."}');
