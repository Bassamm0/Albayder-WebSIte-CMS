-- Indexes to optimize report page queries
-- Run this script to improve report loading performance

-- Index on services StatusId for WHERE SR.StatusId = 5 filter
CREATE INDEX IF NOT EXISTS idx_services_statusid 
ON services(StatusId);

-- Index on services CompletionDate for date filtering and sorting
CREATE INDEX IF NOT EXISTS idx_services_completiondate 
ON services(CompletionDate DESC);

-- Composite index for company-based filtering
CREATE INDEX IF NOT EXISTS idx_branchs_companyid 
ON Branchs(CompnayId);

-- Index on BranchName for branch filtering
CREATE INDEX IF NOT EXISTS idx_branchs_name 
ON Branchs(BranchName);

-- Composite index for completed services with date range
CREATE INDEX IF NOT EXISTS idx_services_status_completion 
ON services(StatusId, CompletionDate DESC);

-- Index for ServiceType filtering
CREATE INDEX IF NOT EXISTS idx_services_servicetype 
ON services(ServiceTypeId);

-- Index for SiteVistType filtering
CREATE INDEX IF NOT EXISTS idx_services_sitevisittype 
ON services(SiteVistTypeId);

-- Composite index for the most common query pattern
CREATE INDEX IF NOT EXISTS idx_services_report_query 
ON services(StatusId, CompletionDate DESC, ServiceTypeId, SiteVistTypeId, BranchId);
