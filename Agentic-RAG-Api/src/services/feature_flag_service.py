import src.services_initialization as service

def is_websearch_enabled():
    return service.dbAccess.sql_get_feature_flag("WebSearch")