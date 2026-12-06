INSERT INTO deals (id, title, customer, description, estimated_deadline, status, created_at) VALUES
('10000000-0000-0000-0000-000000000001', 'Customer support chatbot', 'Example Retail',
 'A chatbot to help customers find answers and contact support.', '2027-03-31', 2, '2026-11-24 10:15:24+00'),
('10000000-0000-0000-0000-000000000002', 'Product quality scanner', 'Example Foods',
 'A system that identifies products requiring inspection.', '2027-06-30', 3, '2026-10-10 11:15:24+00');

INSERT INTO modules (id, name, complexity) VALUES
('20000000-0000-0000-0000-000000000001', 'Authentication', 1),
('20000000-0000-0000-0000-000000000002', 'User management', 1),
('20000000-0000-0000-0000-000000000003', 'Dashboard', 1),
('20000000-0000-0000-0000-000000000004', 'Notification center', 1),
('20000000-0000-0000-0000-000000000005', 'Logging', 1),
('20000000-0000-0000-0000-000000000006', 'Email service', 1),
('20000000-0000-0000-0000-000000000007', 'File upload', 1),
('20000000-0000-0000-0000-000000000008', 'Payment gateway', 2),
('20000000-0000-0000-0000-000000000009', 'Reporting', 2),
('20000000-0000-0000-0000-000000000010', 'Role management', 2),
('20000000-0000-0000-0000-000000000011', 'Search', 2),
('20000000-0000-0000-0000-000000000012', 'Analytics', 2),
('20000000-0000-0000-0000-000000000013', 'Content management', 2),
('20000000-0000-0000-0000-000000000014', 'API integration', 2),
('20000000-0000-0000-0000-000000000015', 'ERP integration', 3),
('20000000-0000-0000-0000-000000000016', 'Legacy system migration', 3),
('20000000-0000-0000-0000-000000000017', 'AI recommendation engine', 3),
('20000000-0000-0000-0000-000000000018', 'Multi-tenant architecture', 3),
('20000000-0000-0000-0000-000000000019', 'Custom workflow', 3),
('20000000-0000-0000-0000-000000000020', 'Real-time data synchronization', 3);

INSERT INTO requirements (id, deal_id, title, description, type, priority, deadline) VALUES
('30000000-0000-0000-0000-000000000001', '10000000-0000-0000-0000-000000000001',
 'Chat interface', 'Provide a chat interface for customer support.', 1, 3, '2027-01-15'),
('30000000-0000-0000-0000-000000000002', '10000000-0000-0000-0000-000000000001',
 'User authentication', 'Authenticate customers before showing personal information.', 1, 2, '2027-01-20'),
('30000000-0000-0000-0000-000000000003', '10000000-0000-0000-0000-000000000001',
 'Knowledge base integration', 'Retrieve answers from the customer knowledge base.', 2, 3, '2027-02-01'),
('30000000-0000-0000-0000-000000000004', '10000000-0000-0000-0000-000000000001',
 'Human support escalation', 'Allow customers to request help from a support employee.', 1, 2, '2027-02-20'),
('30000000-0000-0000-0000-000000000005', '10000000-0000-0000-0000-000000000002',
 'Camera integration', 'Capture product images from the production line.', 2, 3, '2027-01-15'),
('30000000-0000-0000-0000-000000000006', '10000000-0000-0000-0000-000000000002',
 'Quality detection', 'Identify products that require inspection.', 1, 3, '2027-02-15'),
('30000000-0000-0000-0000-000000000007', '10000000-0000-0000-0000-000000000002',
 'Detection dashboard', 'Show product inspection statistics on a dashboard.', 1, 2, '2027-03-15'),
('30000000-0000-0000-0000-000000000008', '10000000-0000-0000-0000-000000000002',
 'Processing performance', 'Keep up with the speed of the production line.', 3, 3, '2027-03-20');

INSERT INTO modules_requirements (module_id, requirement_id) VALUES
('20000000-0000-0000-0000-000000000003', '30000000-0000-0000-0000-000000000001'),
('20000000-0000-0000-0000-000000000001', '30000000-0000-0000-0000-000000000002'),
('20000000-0000-0000-0000-000000000014', '30000000-0000-0000-0000-000000000003'),
('20000000-0000-0000-0000-000000000004', '30000000-0000-0000-0000-000000000004'),
('20000000-0000-0000-0000-000000000014', '30000000-0000-0000-0000-000000000005'),
('20000000-0000-0000-0000-000000000017', '30000000-0000-0000-0000-000000000006'),
('20000000-0000-0000-0000-000000000003', '30000000-0000-0000-0000-000000000007'),
('20000000-0000-0000-0000-000000000020', '30000000-0000-0000-0000-000000000008');

INSERT INTO messages (requirement_id, author, text, send_at) VALUES
('30000000-0000-0000-0000-000000000001', 'Sales', 'The customer has approved the initial chat design.', '2026-11-25 09:30:00+00'),
('30000000-0000-0000-0000-000000000001', 'Developer', 'We can start implementing the interface.', '2026-11-25 10:15:00+00'),
('30000000-0000-0000-0000-000000000005', 'Developer', 'We are testing the camera positioning.', '2026-11-28 09:00:00+00');
