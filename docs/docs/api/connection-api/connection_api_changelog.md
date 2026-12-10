# Connection API changelog

Changes in the Connection REST API between releases. Each section compares the OpenAPI description of a release with the previous one.

<!-- Release sections start here; the newest is first. -->

## 26.1.2

Compared with 26.1.1. API version 5.0. Paths are shown without the `/api/5` prefix.

### Breaking changes

#### `GET /clients/connect-client`

- removed the media type `text/plain` for the response with the status `500`

#### `GET /connection-library/get-design-sets`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /connection-library/get-picture`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `image/png` for the response with the status `401`
- removed the media type `image/png` for the response with the status `500`

#### `GET /connection-library/get-template`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `GET /projects`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/import-iom-file`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/open`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `DELETE /projects/{projectId}/calculation-jobs/{jobId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/calculation-jobs/{jobId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/change-code`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/close`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/calculate`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/calculate-async`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/rawresults-text`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/results`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- added the new `warnNotCalculated` enum value to the `items/messages/messages/items/number` response property for the response status `200`

#### `DELETE /projects/{projectId}/connections/{connectionId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/apply-template`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/calculate`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/calculate-async`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/copy`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/evaluate-expression`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/export-dwg`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/export-ifc`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/export-iom`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `application/xml` for the response with the status `401`
- removed the media type `application/xml` for the response with the status `404`
- removed the media type `application/xml` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/export-iom-connection-data`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `application/xml` for the response with the status `401`
- removed the media type `application/xml` for the response with the status `404`
- removed the media type `application/xml` for the response with the status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/get-default-mapping`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/get-template`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/get-topology`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/load-effects`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/load-effects`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/load-effects`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- the request property `memberLoadings/items/memberId` became required
- the request property `memberLoadings/items/position` became required

#### `PUT /projects/{projectId}/connections/{connectionId}/load-effects`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- the request property `memberLoadings/items/memberId` became required
- the request property `memberLoadings/items/position` became required

#### `POST /projects/{projectId}/connections/{connectionId}/load-effects/calculate-load-extremes`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/load-effects/get-load-settings`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/load-effects/set-load-settings`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `DELETE /projects/{projectId}/connections/{connectionId}/load-effects/{loadEffectId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/load-effects/{loadEffectId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/members`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/members`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/members`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `DELETE /projects/{projectId}/connections/{connectionId}/members/{memberId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/members/{memberId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/members/{memberId}/linkable-properties`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/members/{memberId}/set-bearing-member`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `DELETE /projects/{projectId}/connections/{connectionId}/operations`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/anchor-grid/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/bolt-grid/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/common-properties`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/common-properties`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/contact`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/contact`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact-grid/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/cut`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/cut`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/cut`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/cut/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-member/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-plate/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/pin-grid/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/plate-cut/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-member/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/weld`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/weld`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/weld`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/weld-sizing`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/weld/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/work-plane/{operationId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/{operationId}/linkable-properties`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `DELETE /projects/{projectId}/connections/{connectionId}/parameters`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/parameters`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/parameters`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/parameters`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/parameters/linkable-properties`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/parameters/links`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/parameters/links`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `DELETE /projects/{projectId}/connections/{connectionId}/parameters/links/{linkId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `DELETE /projects/{projectId}/connections/{connectionId}/parameters/{key}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/presentations`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/presentations/text`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/production-cost`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/propose`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/publish`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/rawresults-text`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/reports/htmlZip`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/json` for the response with the status `401`
- removed the media type `text/json` for the response with the status `404`
- removed the media type `text/json` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/reports/pdf`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/json` for the response with the status `401`
- removed the media type `text/json` for the response with the status `404`
- removed the media type `text/json` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/reports/word`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/json` for the response with the status `401`
- removed the media type `text/json` for the response with the status `404`
- removed the media type `text/json` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/templates`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/json` for the response with the status `401`
- removed the media type `text/json` for the response with the status `404`
- removed the media type `text/json` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/templates`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/templates/create-from-connection`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/connections/{connectionId}/templates/explode`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/json` for the response with the status `401`
- removed the media type `text/json` for the response with the status `404`
- removed the media type `text/json` for the response with the status `422`
- removed the media type `text/json` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `422`
- removed the media type `text/plain` for the response with the status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/templates/{templateId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/json` for the response with the status `401`
- removed the media type `text/json` for the response with the status `404`
- removed the media type `text/json` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/templates/{templateId}/common-properties`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/connections/{connectionId}/templates/{templateId}/common-properties`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/json` for the response with the status `401`
- removed the media type `text/json` for the response with the status `404`
- removed the media type `text/json` for the response with the status `422`
- removed the media type `text/json` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `422`
- removed the media type `text/plain` for the response with the status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/templates/{templateId}/explode`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/json` for the response with the status `401`
- removed the media type `text/json` for the response with the status `404`
- removed the media type `text/json` for the response with the status `422`
- removed the media type `text/json` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `422`
- removed the media type `text/plain` for the response with the status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/templates/{templateId}/load-defaults`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/connections/{connectionId}/templates/{templateInstanceId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/download`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `application/octet-stream` for the response with the status `401`
- removed the media type `application/octet-stream` for the response with the status `404`
- removed the media type `application/octet-stream` for the response with the status `500`

#### `GET /projects/{projectId}/get-default-mapping`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/bolt-assemblies`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/materials/bolt-assemblies`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/bolt-grade`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/materials/bolt-grade`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/concrete`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/materials/concrete`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/cross-sections`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/materials/cross-sections`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/materials/cross-sections/library/{cssId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/materials/cross-sections/parametric`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/cross-sections/parametric/shapes`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/cross-sections/parametric/shapes/{shapeType}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/materials/cross-sections/parametric/{cssId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/cross-sections/{cssId}`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/cross-sections/{cssId}/geometry`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/headed-stud-grade`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/materials/headed-stud-grade`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/pin`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/materials/pin`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/reinforcement`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/materials/reinforcement`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/steel`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/materials/steel`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/welding`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/materials/welding`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `GET /projects/{projectId}/materials/{materialType}/library`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/reports/pdf`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/json` for the response with the status `401`
- removed the media type `text/json` for the response with the status `404`
- removed the media type `text/json` for the response with the status `422`
- removed the media type `text/json` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `422`
- removed the media type `text/plain` for the response with the status `500`

#### `POST /projects/{projectId}/reports/word`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`
- removed the media type `text/json` for the response with the status `401`
- removed the media type `text/json` for the response with the status `404`
- removed the media type `text/json` for the response with the status `422`
- removed the media type `text/json` for the response with the status `500`
- removed the media type `text/plain` for the response with the status `401`
- removed the media type `text/plain` for the response with the status `404`
- removed the media type `text/plain` for the response with the status `422`
- removed the media type `text/plain` for the response with the status `500`

#### `GET /projects/{projectId}/settings`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `PUT /projects/{projectId}/settings`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

#### `POST /projects/{projectId}/update-iom-file`

- the endpoint no longer allows anonymous access and now only accepts `ClientId`

### Other changes

#### Schemas

- the component security scheme `ClientId` was added

#### `GET /clients/connect-client`

- added the media type `application/problem+json` for the response with the status `500`

#### `GET /clients/idea-service-version`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /connection-library/get-design-sets`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /connection-library/get-picture`

- added the media type `application/problem+json` for the response with the status `401`
- added the media type `application/problem+json` for the response with the status `500`

#### `GET /connection-library/get-template`

- added the media type `application/problem+json` for the response with the status `401`
- added the media type `application/problem+json` for the response with the status `404`
- added the media type `application/problem+json` for the response with the status `500`

#### `GET /projects`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/import-iom-file`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/open`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `DELETE /projects/{projectId}/calculation-jobs/{jobId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/calculation-jobs/{jobId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/change-code`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `501`

#### `GET /projects/{projectId}/close`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/calculate`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/calculate-async`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/rawresults-text`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/results`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/apply-template`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/calculate`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/calculate-async`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/copy`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/evaluate-expression`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/export-ifc`

- added the media type `application/problem+json` for the response with the status `401`
- added the media type `application/problem+json` for the response with the status `404`
- added the media type `application/problem+json` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/export-iom`

- added the media type `application/problem+json` for the response with the status `401`
- added the media type `application/problem+json` for the response with the status `404`
- added the media type `application/problem+json` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/export-iom-connection-data`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/get-default-mapping`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/get-template`

- added the media type `application/problem+json` for the response with the status `401`
- added the media type `application/problem+json` for the response with the status `404`
- added the media type `application/problem+json` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/get-topology`

- added the media type `application/problem+json` for the response with the status `401`
- added the media type `application/problem+json` for the response with the status `404`
- added the media type `application/problem+json` for the response with the status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/load-effects`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/load-effects`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`
- the response property `items/memberLoadings/items/memberId` became required for the status `200`
- the response property `items/memberLoadings/items/position` became required for the status `200`

#### `POST /projects/{projectId}/connections/{connectionId}/load-effects`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`
- the response property `memberLoadings/items/memberId` became required for the status `200`
- the response property `memberLoadings/items/position` became required for the status `200`

#### `PUT /projects/{projectId}/connections/{connectionId}/load-effects`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`
- the response property `memberLoadings/items/memberId` became required for the status `200`
- the response property `memberLoadings/items/position` became required for the status `200`

#### `POST /projects/{projectId}/connections/{connectionId}/load-effects/calculate-load-extremes`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`
- the response property `items/memberLoadings/items/memberId` became required for the status `200`
- the response property `items/memberLoadings/items/position` became required for the status `200`

#### `GET /projects/{projectId}/connections/{connectionId}/load-effects/get-load-settings`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/load-effects/set-load-settings`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/load-effects/{loadEffectId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/load-effects/{loadEffectId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`
- the response property `memberLoadings/items/memberId` became required for the status `200`
- the response property `memberLoadings/items/position` became required for the status `200`

#### `GET /projects/{projectId}/connections/{connectionId}/members`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/members`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/members`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/members/{memberId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/members/{memberId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/members/{memberId}/linkable-properties`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/members/{memberId}/set-bearing-member`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/operations`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/anchor-grid/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/bolt-grid/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/common-properties`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/common-properties`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/contact`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/contact`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact-grid/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/cut`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/cut`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/cut`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/cut/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-member/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-plate/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/pin-grid/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/plate-cut/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-member/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/weld`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/weld`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/weld`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/weld-sizing`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `501`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/weld/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/work-plane/{operationId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/{operationId}/linkable-properties`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/parameters`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/parameters`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/parameters`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/parameters`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/parameters/linkable-properties`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/parameters/links`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/parameters/links`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/parameters/links/{linkId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/parameters/{key}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/presentations`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/presentations/text`

- added the media type `application/problem+json` for the response with the status `401`
- added the media type `application/problem+json` for the response with the status `404`
- added the media type `application/problem+json` for the response with the status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/production-cost`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/propose`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/publish`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/rawresults`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/rawresults-text`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/rawresults/load-effects`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/rawresults/load-effects/{loadEffectId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/reports/htmlZip`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/reports/pdf`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/reports/word`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/results`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/results/load-effects`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/results/load-effects/{loadEffectId}`

- endpoint added

#### `DELETE /projects/{projectId}/connections/{connectionId}/templates`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/templates`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/templates/create-from-connection`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/templates/explode`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `DELETE /projects/{projectId}/connections/{connectionId}/templates/{templateId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/templates/{templateId}/common-properties`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/connections/{connectionId}/templates/{templateId}/common-properties`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/templates/{templateId}/explode`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/connections/{connectionId}/templates/{templateId}/load-defaults`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/connections/{connectionId}/templates/{templateInstanceId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/download`

- added the media type `application/problem+json` for the response with the status `401`
- added the media type `application/problem+json` for the response with the status `404`
- added the media type `application/problem+json` for the response with the status `500`

#### `GET /projects/{projectId}/get-default-mapping`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `501`

#### `GET /projects/{projectId}/materials`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/bolt-assemblies`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/materials/bolt-assemblies`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/bolt-grade`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/materials/bolt-grade`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/concrete`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/materials/concrete`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/cross-sections`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/materials/cross-sections`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/materials/cross-sections/library/{cssId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/materials/cross-sections/parametric`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/cross-sections/parametric/shapes`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/cross-sections/parametric/shapes/{shapeType}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/materials/cross-sections/parametric/{cssId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `409`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/cross-sections/{cssId}`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/cross-sections/{cssId}/geometry`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/headed-stud-grade`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/materials/headed-stud-grade`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/pin`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/materials/pin`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/reinforcement`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/materials/reinforcement`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/steel`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/materials/steel`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/welding`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/materials/welding`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/materials/{materialType}/library`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/reports/pdf`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/reports/word`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `GET /projects/{projectId}/settings`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `PUT /projects/{projectId}/settings`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

#### `POST /projects/{projectId}/update-iom-file`

- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `401`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `404`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `422`
- media type `application/json` was changed to a more specific media type `application/problem+json` for the response status `500`

## 26.1.1

Compared with 26.1.0. API version 5.0. Paths are shown without the `/api/5` prefix.

### Breaking changes

#### `DELETE /projects/{projectId}/connections/{connectionId}/templates/{templateId}`

- for the `path` request parameter `templateId`, the `type/format` was changed from `string/uuid` to `integer/int32`

#### `GET /projects/{projectId}/connections/{connectionId}/templates/{templateId}/common-properties`

- for the `path` request parameter `templateId`, the `type/format` was changed from `string/uuid` to `integer/int32`

#### `PUT /projects/{projectId}/connections/{connectionId}/templates/{templateId}/common-properties`

- for the `path` request parameter `templateId`, the `type/format` was changed from `string/uuid` to `integer/int32`

#### `POST /projects/{projectId}/connections/{connectionId}/templates/{templateId}/explode`

- for the `path` request parameter `templateId`, the `type/format` was changed from `string/uuid` to `integer/int32`

#### `POST /projects/{projectId}/connections/{connectionId}/templates/{templateId}/load-defaults`

- for the `path` request parameter `templateId`, the `type/format` was changed from `string/uuid` to `integer/int32`

### Other changes

#### `POST /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/anchor-grid/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/bolt-grid/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/contact`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/contact`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact-grid/{operationId}`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/cut`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/cut`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/cut/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-member/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-plate/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/pin-grid/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/plate-cut/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-member/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/weld`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/weld`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/weld/{operationId}`

- added the non-success response with the status `409`

#### `POST /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- added the non-success response with the status `409`

#### `GET /projects/{projectId}/connections/{connectionId}/operations/work-plane/{operationId}`

- added the non-success response with the status `409`

#### `PUT /projects/{projectId}/materials/cross-sections/library/{cssId}`

- endpoint added

## 26.1.0

Compared with 26.0.5. API version 4.0 to 5.0. Paths are shown without the `/api/5` prefix.

### Breaking changes

#### `POST /projects/{projectId}/connections/{connectionId}/apply-template`

- the request property `connectionTemplate` became not nullable
- the request property `mapping/conversions` became not nullable
- the request property `connectionTemplate` became required
- the request property `mapping` became required
- the request property `mapping/conversions` became required
- the request property `mapping/conversions/items/oneOf[#/components/schemas/BoltAssemblyTemplateConversion]/allOf[subschema #2]/$type` with a default value became required
- the request property `mapping/conversions/items/oneOf[#/components/schemas/BoltGradeTemplateConversion]/allOf[subschema #2]/$type` with a default value became required
- the request property `mapping/conversions/items/oneOf[#/components/schemas/CleatTemplateConversion]/allOf[subschema #2]/$type` with a default value became required
- the request property `mapping/conversions/items/oneOf[#/components/schemas/ConcreteTemplateConversion]/allOf[subschema #2]/$type` with a default value became required
- the request property `mapping/conversions/items/oneOf[#/components/schemas/CssTemplateConversion]/allOf[subschema #2]/$type` with a default value became required
- the request property `mapping/conversions/items/oneOf[#/components/schemas/ElectrodeTemplateConversion]/allOf[subschema #2]/$type` with a default value became required
- the request property `mapping/conversions/items/oneOf[#/components/schemas/MemberTemplateConversion]/allOf[subschema #2]/$type` with a default value became required
- the request property `mapping/conversions/items/oneOf[#/components/schemas/PinTemplateConversion]/allOf[subschema #2]/$type` with a default value became required
- the request property `mapping/conversions/items/oneOf[#/components/schemas/PlateMaterialTemplateConversion]/allOf[subschema #2]/$type` with a default value became required
- the request property `mapping/conversions/items/oneOf[#/components/schemas/TimberTemplateConversion]/allOf[subschema #2]/$type` with a default value became required

#### `GET /projects/{projectId}/connections/{connectionId}/export-iom-connection-data`

- the `beams/items/plates/items/material` response's property `type` changed from `string` to `object` for status `200` (shared schema: `PlateData`, also at `foldedPlates/items/plates/items/material`, `plates/items/material`)

### Other changes

#### Schemas

- removed the schema `ConcreteBlock`

#### `GET /projects`

- added the optional property `items/connections/items/steelEdition` to the response with the `200` status
- added the optional property `items/projectInfo/steelEdition` to the response with the `200` status
- removed the optional property `items/connections/items/isCalculated` from the response with the `200` status

#### `POST /projects`

- added the new optional request property `steelEdition`
- added the optional property `connections/items/steelEdition` to the response with the `200` status
- added the optional property `projectInfo/steelEdition` to the response with the `200` status
- removed the optional property `connections/items/isCalculated` from the response with the `200` status

#### `POST /projects/import-iom-file`

- added the optional property `connections/items/steelEdition` to the response with the `200` status
- added the optional property `projectInfo/steelEdition` to the response with the `200` status
- removed the optional property `connections/items/isCalculated` from the response with the `200` status

#### `POST /projects/open`

- added the optional property `connections/items/steelEdition` to the response with the `200` status
- added the optional property `projectInfo/steelEdition` to the response with the `200` status
- removed the optional property `connections/items/isCalculated` from the response with the `200` status

#### `GET /projects/{projectId}`

- added the optional property `connections/items/steelEdition` to the response with the `200` status
- added the optional property `projectInfo/steelEdition` to the response with the `200` status
- removed the optional property `connections/items/isCalculated` from the response with the `200` status

#### `PUT /projects/{projectId}`

- added the new optional request property `steelEdition`
- added the optional property `connections/items/steelEdition` to the response with the `200` status
- added the optional property `projectInfo/steelEdition` to the response with the `200` status
- removed the optional property `connections/items/isCalculated` from the response with the `200` status

#### `GET /projects/{projectId}/connections`

- added the optional property `items/steelEdition` to the response with the `200` status
- removed the optional property `items/isCalculated` from the response with the `200` status

#### `POST /projects/{projectId}/connections`

- added the optional property `steelEdition` to the response with the `200` status
- removed the optional property `isCalculated` from the response with the `200` status

#### `POST /projects/{projectId}/connections/results`

- added the optional property `items/checkResAnchor/items/loadCaseId` to the response with the `200` status
- added the optional property `items/checkResBolt/items/loadCaseId` to the response with the `200` status

#### `DELETE /projects/{projectId}/connections/{connectionId}`

- added the optional property `items/steelEdition` to the response with the `200` status
- removed the optional property `items/isCalculated` from the response with the `200` status

#### `GET /projects/{projectId}/connections/{connectionId}`

- added the optional property `steelEdition` to the response with the `200` status
- removed the optional property `isCalculated` from the response with the `200` status

#### `PUT /projects/{projectId}/connections/{connectionId}`

- added the new optional request property `steelEdition`
- added the optional property `steelEdition` to the response with the `200` status
- removed the optional property `isCalculated` from the response with the `200` status

#### `POST /projects/{projectId}/connections/{connectionId}/copy`

- added the optional property `steelEdition` to the response with the `200` status
- removed the optional property `isCalculated` from the response with the `200` status

#### `GET /projects/{projectId}/connections/{connectionId}/export-iom-connection-data`

- added the optional property `anchorGrids/items/concreteBlock/element` to the response with the `200` status
- added the optional property `anchorGrids/items/concreteBlock/id` to the response with the `200` status
- added the optional property `anchorGrids/items/concreteBlock/typeName` to the response with the `200` status
- added the optional property `anchorGrids/items/originalModelId` to the response with the `200` status
- added the optional property `beams/items/plates/items/material/element` to the response with the `200` status (shared schema: `PlateData`, also at `foldedPlates/items/plates/items/material/element`, `plates/items/material/element`)
- added the optional property `beams/items/plates/items/material/id` to the response with the `200` status (shared schema: `PlateData`, also at `foldedPlates/items/plates/items/material/id`, `plates/items/material/id`)
- added the optional property `beams/items/plates/items/material/typeName` to the response with the `200` status (shared schema: `PlateData`, also at `foldedPlates/items/plates/items/material/typeName`, `plates/items/material/typeName`)
- added the optional property `boltGrids/items/originalModelId` to the response with the `200` status
- added the optional property `pinGrids/items/originalModelId` to the response with the `200` status
- removed the optional property `anchorGrids/items/concreteBlock/height` from the response with the `200` status
- removed the optional property `anchorGrids/items/concreteBlock/lenght` from the response with the `200` status
- removed the optional property `anchorGrids/items/concreteBlock/material` from the response with the `200` status
- removed the optional property `anchorGrids/items/concreteBlock/width` from the response with the `200` status
- the response property `beams/items/plates/items/material` became not nullable for the status `200` (shared schema: `PlateData`, also at `foldedPlates/items/plates/items/material`, `plates/items/material`)
- the `beams/items/plates/items/material` response's property `type` changed from `string` to `object` for status `200` (backward compatible) (shared schema: `PlateData`, also at `foldedPlates/items/plates/items/material`, `plates/items/material`)

#### `POST /projects/{projectId}/connections/{connectionId}/get-default-mapping`

- the response property `conversions` became not nullable for the status `200`
- the response property `conversions` became required for the status `200`
- the response property `conversions/items/oneOf[#/components/schemas/BoltAssemblyTemplateConversion]/allOf[subschema #2]/$type` became required for the status `200`
- the response property `conversions/items/oneOf[#/components/schemas/BoltGradeTemplateConversion]/allOf[subschema #2]/$type` became required for the status `200`
- the response property `conversions/items/oneOf[#/components/schemas/CleatTemplateConversion]/allOf[subschema #2]/$type` became required for the status `200`
- the response property `conversions/items/oneOf[#/components/schemas/ConcreteTemplateConversion]/allOf[subschema #2]/$type` became required for the status `200`
- the response property `conversions/items/oneOf[#/components/schemas/CssTemplateConversion]/allOf[subschema #2]/$type` became required for the status `200`
- the response property `conversions/items/oneOf[#/components/schemas/ElectrodeTemplateConversion]/allOf[subschema #2]/$type` became required for the status `200`
- the response property `conversions/items/oneOf[#/components/schemas/MemberTemplateConversion]/allOf[subschema #2]/$type` became required for the status `200`
- the response property `conversions/items/oneOf[#/components/schemas/PinTemplateConversion]/allOf[subschema #2]/$type` became required for the status `200`
- the response property `conversions/items/oneOf[#/components/schemas/PlateMaterialTemplateConversion]/allOf[subschema #2]/$type` became required for the status `200`
- the response property `conversions/items/oneOf[#/components/schemas/TimberTemplateConversion]/allOf[subschema #2]/$type` became required for the status `200`

#### `DELETE /projects/{projectId}/connections/{connectionId}/load-effects`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/members`

- added the optional property `items/position/alignedPlate/partTypeSequence` to the response with the `200` status (shared schema: `ConAlignedPlate`, also at `items/position/relatedPlate/partTypeSequence`)

#### `POST /projects/{projectId}/connections/{connectionId}/members`

- added the new optional request property `position/alignedPlate/partTypeSequence` (shared schema: `ConAlignedPlate`, also at `position/relatedPlate/partTypeSequence`)
- added the optional property `position/alignedPlate/partTypeSequence` to the response with the `200` status (shared schema: `ConAlignedPlate`, also at `position/relatedPlate/partTypeSequence`)

#### `PUT /projects/{projectId}/connections/{connectionId}/members`

- added the new optional request property `position/alignedPlate/partTypeSequence` (shared schema: `ConAlignedPlate`, also at `position/relatedPlate/partTypeSequence`)
- added the optional property `position/alignedPlate/partTypeSequence` to the response with the `200` status (shared schema: `ConAlignedPlate`, also at `position/relatedPlate/partTypeSequence`)

#### `GET /projects/{projectId}/connections/{connectionId}/members/{memberId}`

- added the optional property `position/alignedPlate/partTypeSequence` to the response with the `200` status (shared schema: `ConAlignedPlate`, also at `position/relatedPlate/partTypeSequence`)

#### `GET /projects/{projectId}/connections/{connectionId}/members/{memberId}/linkable-properties`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/members/{memberId}/set-bearing-member`

- added the optional property `position/alignedPlate/partTypeSequence` to the response with the `200` status (shared schema: `ConAlignedPlate`, also at `position/relatedPlate/partTypeSequence`)

#### `GET /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/anchor-grid`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/anchor-grid/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/bolt-grid`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/bolt-grid/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/contact`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/contact`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/contact-grid`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact-grid/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/contact/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/cut`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/cut`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/cut`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/cut/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/negative-member`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-member/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/negative-plate`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/negative-plate/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/pin-grid`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/pin-grid/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/plate-cut`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/plate-cut/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/stiffening-member`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-member/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/stiffening-plate/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/weld`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/weld`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/weld`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/weld/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/operations/work-plane`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/work-plane/{operationId}`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/operations/{operationId}/linkable-properties`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/parameters`

- added the optional property `items/valueType` to the response with the `200` status

#### `POST /projects/{projectId}/connections/{connectionId}/parameters`

- endpoint added

#### `PUT /projects/{projectId}/connections/{connectionId}/parameters`

- added the new optional request property `items/description`
- added the new optional request property `items/isVisible`
- added the new optional request property `items/valueType`
- added the optional property `parameters/items/valueType` to the response with the `200` status

#### `GET /projects/{projectId}/connections/{connectionId}/parameters/linkable-properties`

- endpoint added

#### `GET /projects/{projectId}/connections/{connectionId}/parameters/links`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/parameters/links`

- endpoint added

#### `DELETE /projects/{projectId}/connections/{connectionId}/parameters/links/{linkId}`

- endpoint added

#### `DELETE /projects/{projectId}/connections/{connectionId}/parameters/{key}`

- endpoint added

#### `POST /projects/{projectId}/connections/{connectionId}/templates/{templateId}/load-defaults`

- added the optional property `parameters/items/valueType` to the response with the `200` status

#### `GET /projects/{projectId}/get-default-mapping`

- added the non-success response with the status `501`

#### `GET /projects/{projectId}/materials/cross-sections`

- added the optional property `items/definition` to the response with the `200` status
- added the optional property `items/id` to the response with the `200` status
- added the optional property `items/name` to the response with the `200` status
- the `items/` response's property `type` was narrowed from `any` to `object` for status `200`

#### `POST /projects/{projectId}/materials/cross-sections`

- the response's body `type` was narrowed from `any` to `object` for status `200`
- added the optional property `definition` to the response with the `200` status
- added the optional property `id` to the response with the `200` status
- added the optional property `name` to the response with the `200` status

#### `POST /projects/{projectId}/materials/cross-sections/parametric`

- endpoint added

#### `GET /projects/{projectId}/materials/cross-sections/parametric/shapes`

- endpoint added

#### `GET /projects/{projectId}/materials/cross-sections/parametric/shapes/{shapeType}`

- endpoint added

#### `PUT /projects/{projectId}/materials/cross-sections/parametric/{cssId}`

- endpoint added

#### `GET /projects/{projectId}/materials/cross-sections/{cssId}`

- endpoint added

#### `GET /projects/{projectId}/materials/cross-sections/{cssId}/geometry`

- endpoint added

#### `POST /projects/{projectId}/update-iom-file`

- added the optional property `connections/items/steelEdition` to the response with the `200` status
- added the optional property `projectInfo/steelEdition` to the response with the `200` status
- removed the optional property `connections/items/isCalculated` from the response with the `200` status

### Known issues

- The OpenAPI description of 26.1.0 lists the IOM types `CutData`, `CutBeamByBeamData`, `ConcreteBlockData` and `WeldData` with `id` only. The service still returns all their properties; only their description is missing. Clients generated from this description may drop these properties.
