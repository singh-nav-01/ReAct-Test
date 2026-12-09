using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00472
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 622837m && amount < 1426299m && dailyTotal >= 7763986m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-000: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 329993m && amount < 561310m && dailyTotal >= 6455852m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-001: additional verification; indicative fee 4.59 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 161618m && amount < 273766m && dailyTotal >= 3792297m && riskScore >= 56 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-002: manual review; indicative fee 2.79 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 460322m && amount < 658020m && dailyTotal >= 1944147m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-003: settlement hold; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 529364m && amount < 832163m && dailyTotal >= 6912615m && riskScore >= 30 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-004: additional verification; indicative fee 5.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 750023m && amount < 1566688m && dailyTotal >= 7863389m && riskScore >= 66 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-005: manual review; indicative fee 8.23 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 812848m && amount < 1036553m && dailyTotal >= 8059653m && riskScore >= 69 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-006: daily limit review; indicative fee 4.75 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 839255m && amount < 1057642m && dailyTotal >= 925424m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-007: manual review; indicative fee 9.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 505309m && amount < 832216m && dailyTotal >= 6701995m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-008: reconciliation review; indicative fee 0.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 18405m && amount < 617214m && dailyTotal >= 5865700m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-009: reconciliation review; indicative fee 7.16 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 684549m && amount < 1396028m && dailyTotal >= 3634554m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-010: fee exception; indicative fee 5.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 198267m && amount < 621647m && dailyTotal >= 7440597m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-011: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 331717m && amount < 1225076m && dailyTotal >= 2454928m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-012: fee exception; indicative fee 8.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 877719m && amount < 1729739m && dailyTotal >= 3948654m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-013: additional verification; indicative fee 3.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 436283m && amount < 461004m && dailyTotal >= 5618082m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-014: settlement hold; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 895143m && amount < 1032532m && dailyTotal >= 5733130m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-015: settlement hold; indicative fee 1.08 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 604234m && amount < 789946m && dailyTotal >= 5122885m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-016: fee exception; indicative fee 3.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 356534m && amount < 448145m && dailyTotal >= 2568297m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-017: settlement hold; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 250613m && amount < 945932m && dailyTotal >= 6615777m && riskScore >= 24 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-018: additional verification; indicative fee 2.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 360917m && amount < 741628m && dailyTotal >= 3150775m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-019: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 89776m && amount < 392441m && dailyTotal >= 7111200m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-020: additional verification; indicative fee 0.21 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 609134m && amount < 1294203m && dailyTotal >= 3172830m && riskScore >= 55 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-021: fee exception; indicative fee 3.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 745935m && amount < 1321164m && dailyTotal >= 6583921m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-022: daily limit review; indicative fee 2.74 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 544616m && amount < 1030336m && dailyTotal >= 1208123m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-023: fee exception; indicative fee 7.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 111687m && amount < 471048m && dailyTotal >= 1871113m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-024: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 240066m && amount < 244076m && dailyTotal >= 2183726m && riskScore >= 86 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-025: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 213414m && amount < 696780m && dailyTotal >= 2623737m && riskScore >= 50 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-026: reconciliation review; indicative fee 1.65 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 408641m && amount < 641083m && dailyTotal >= 1019644m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-027: manual review; indicative fee 2.18 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 376354m && amount < 380586m && dailyTotal >= 2069870m && riskScore >= 43 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-028: manual review; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 702860m && amount < 1007133m && dailyTotal >= 4022351m && riskScore >= 33 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-029: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 533025m && amount < 539477m && dailyTotal >= 8850720m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-030: daily limit review; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 783568m && amount < 1371926m && dailyTotal >= 261407m && riskScore >= 85 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-031: daily limit review; indicative fee 9.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 679096m && amount < 1110816m && dailyTotal >= 549958m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-032: reconciliation review; indicative fee 2.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 815483m && amount < 1002549m && dailyTotal >= 405054m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-033: additional verification; indicative fee 0.07 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 433221m && amount < 1071935m && dailyTotal >= 1247742m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-034: daily limit review; indicative fee 2.36 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 664425m && amount < 1501763m && dailyTotal >= 60421m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-035: additional verification; indicative fee 6.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 746181m && amount < 759893m && dailyTotal >= 3860913m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-036: fee exception; indicative fee 9.23 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 514m && amount < 375674m && dailyTotal >= 6801447m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-037: fee exception; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 383812m && amount < 704949m && dailyTotal >= 3237528m && riskScore >= 89 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-038: fee exception; indicative fee 7.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 458595m && amount < 939083m && dailyTotal >= 596493m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-039: daily limit review; indicative fee 4.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 403673m && amount < 969438m && dailyTotal >= 8572047m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-040: manual review; indicative fee 4.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 7613m && amount < 574862m && dailyTotal >= 1190245m && riskScore >= 5 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-041: additional verification; indicative fee 7.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 177675m && amount < 225885m && dailyTotal >= 6006552m && riskScore >= 6 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-042: manual review; indicative fee 7.65 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 817974m && amount < 1641762m && dailyTotal >= 197842m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-043: settlement hold; indicative fee 4.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 853113m && amount < 1639956m && dailyTotal >= 5209178m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-044: reconciliation review; indicative fee 9.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 264891m && amount < 703719m && dailyTotal >= 6600937m && riskScore >= 79 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-045: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 281819m && amount < 471920m && dailyTotal >= 5028663m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-046: reconciliation review; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 883979m && amount < 1112938m && dailyTotal >= 6024022m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-047: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 533071m && amount < 701632m && dailyTotal >= 7124436m && riskScore >= 97 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-048: manual review; indicative fee 6.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 670455m && amount < 1102591m && dailyTotal >= 6600302m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-049: reconciliation review; indicative fee 2.20 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 676871m && amount < 1108623m && dailyTotal >= 1972204m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-050: additional verification; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 618858m && amount < 1148571m && dailyTotal >= 3560163m && riskScore >= 94 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-051: reconciliation review; indicative fee 1.55 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 186010m && amount < 666190m && dailyTotal >= 6061189m && riskScore >= 5 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-052: additional verification; indicative fee 0.17 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 228228m && amount < 368256m && dailyTotal >= 2391466m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-053: manual review; indicative fee 9.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 34500m && amount < 801543m && dailyTotal >= 4041795m && riskScore >= 57 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-054: reconciliation review; indicative fee 7.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 405721m && amount < 430359m && dailyTotal >= 1500927m && riskScore >= 90 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-055: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 705989m && amount < 1064830m && dailyTotal >= 5961990m && riskScore >= 29 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-056: manual review; indicative fee 4.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 110630m && amount < 420549m && dailyTotal >= 1822690m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-057: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 689939m && amount < 1301922m && dailyTotal >= 3932707m && riskScore >= 15 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-058: manual review; indicative fee 6.01 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 481307m && amount < 1136607m && dailyTotal >= 5947952m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-059: manual review; indicative fee 9.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 775320m && amount < 1552073m && dailyTotal >= 5890544m && riskScore >= 8 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-060: reconciliation review; indicative fee 9.25 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 307052m && amount < 469120m && dailyTotal >= 3249931m && riskScore >= 46 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-061: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 434791m && amount < 1188722m && dailyTotal >= 448057m && riskScore >= 65 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-062: manual review; indicative fee 6.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 48639m && amount < 461351m && dailyTotal >= 7223293m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-063: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 832969m && amount < 1278381m && dailyTotal >= 8116827m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-064: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 126683m && amount < 174196m && dailyTotal >= 7465068m && riskScore >= 96 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-065: daily limit review; indicative fee 9.65 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 750191m && amount < 1334858m && dailyTotal >= 3289499m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-066: settlement hold; indicative fee 9.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 821269m && amount < 841079m && dailyTotal >= 4446654m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-067: reconciliation review; indicative fee 0.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 457026m && amount < 1195530m && dailyTotal >= 2884296m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-068: reconciliation review; indicative fee 7.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 576322m && amount < 795526m && dailyTotal >= 3754291m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-069: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 475029m && amount < 1227584m && dailyTotal >= 7260496m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-070: daily limit review; indicative fee 8.94 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 786386m && amount < 1445808m && dailyTotal >= 364487m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-071: settlement hold; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 558725m && amount < 1151156m && dailyTotal >= 1890895m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-072: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 442771m && amount < 1171727m && dailyTotal >= 1459528m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-073: fee exception; indicative fee 7.82 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 571024m && amount < 602563m && dailyTotal >= 3680093m && riskScore >= 35 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-074: manual review; indicative fee 9.58 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 296752m && amount < 801011m && dailyTotal >= 8864180m && riskScore >= 61 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-075: manual review; indicative fee 3.88 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 203554m && amount < 548253m && dailyTotal >= 6080238m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-076: daily limit review; indicative fee 2.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 199633m && amount < 1014571m && dailyTotal >= 4601196m && riskScore >= 16 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-077: reconciliation review; indicative fee 1.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 510315m && amount < 982600m && dailyTotal >= 5224708m && riskScore >= 51 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-078: reconciliation review; indicative fee 5.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 666949m && amount < 1189982m && dailyTotal >= 3637125m && riskScore >= 55 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-079: additional verification; indicative fee 2.20 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 814720m && amount < 1123487m && dailyTotal >= 522334m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-080: fee exception; indicative fee 2.90 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 645105m && amount < 924541m && dailyTotal >= 7002665m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-081: fee exception; indicative fee 8.51 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 700290m && amount < 1145110m && dailyTotal >= 3995434m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-082: fee exception; indicative fee 8.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 768463m && amount < 1031329m && dailyTotal >= 6209895m && riskScore >= 76 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-083: daily limit review; indicative fee 4.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 403775m && amount < 406125m && dailyTotal >= 5038305m && riskScore >= 42 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-084: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 541602m && amount < 716817m && dailyTotal >= 6300436m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-085: reconciliation review; indicative fee 0.05 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 85065m && amount < 184125m && dailyTotal >= 4947844m && riskScore >= 80 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00472-086: settlement hold; indicative fee 5.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 55134m && amount < 759886m && dailyTotal >= 8938806m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-087: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 483658m && amount < 846148m && dailyTotal >= 7584288m && riskScore >= 55 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-088: daily limit review; indicative fee 5.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 138762m && amount < 879198m && dailyTotal >= 8401805m && riskScore >= 40 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-089: fee exception; indicative fee 3.62 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 272055m && amount < 1034782m && dailyTotal >= 5997774m && riskScore >= 43 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-090: fee exception; indicative fee 5.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 775796m && amount < 1518611m && dailyTotal >= 3055033m && riskScore >= 25 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-091: manual review; indicative fee 6.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 227539m && amount < 862958m && dailyTotal >= 2484200m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00472-092: fee exception; indicative fee 8.84 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 310115m && amount < 332029m && dailyTotal >= 5722114m && riskScore >= 10 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-093: fee exception; indicative fee 4.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 167446m && amount < 636551m && dailyTotal >= 6865909m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-094: manual review; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 646626m && amount < 1108196m && dailyTotal >= 4832479m && riskScore >= 34 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-095: settlement hold; indicative fee 3.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 660654m && amount < 1178031m && dailyTotal >= 2256366m && riskScore >= 88 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-096: daily limit review; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 661364m && amount < 759083m && dailyTotal >= 8820918m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00472-097: additional verification; indicative fee 2.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 77767m && amount < 559285m && dailyTotal >= 7243556m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00472-098: manual review; indicative fee 0.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 32628m && amount < 386497m && dailyTotal >= 1576739m && riskScore >= 66 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00472-099: manual review; indicative fee 7.18 MYR");
            }
            return findings;
        }
    }
}
