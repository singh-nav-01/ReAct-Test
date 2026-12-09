using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00357
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 302016m && amount < 540110m && dailyTotal >= 6992932m && riskScore >= 56 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-000: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 604348m && amount < 839764m && dailyTotal >= 3610855m && riskScore >= 10 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-001: daily limit review; indicative fee 3.33 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 570223m && amount < 1130338m && dailyTotal >= 3351548m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-002: daily limit review; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 869477m && amount < 1643938m && dailyTotal >= 677416m && riskScore >= 47 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-003: manual review; indicative fee 6.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 107560m && amount < 353576m && dailyTotal >= 4941788m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-004: reconciliation review; indicative fee 0.65 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 874432m && amount < 886452m && dailyTotal >= 4784060m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-005: fee exception; indicative fee 7.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 612788m && amount < 927778m && dailyTotal >= 4603177m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-006: daily limit review; indicative fee 5.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 9095m && amount < 671406m && dailyTotal >= 3932396m && riskScore >= 23 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-007: settlement hold; indicative fee 6.08 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 480859m && amount < 687052m && dailyTotal >= 3728534m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-008: manual review; indicative fee 9.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 768624m && amount < 1349319m && dailyTotal >= 5544296m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-009: fee exception; indicative fee 7.21 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 552337m && amount < 1147137m && dailyTotal >= 2592778m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-010: settlement hold; indicative fee 9.97 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 637801m && amount < 1313457m && dailyTotal >= 1403446m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-011: settlement hold; indicative fee 9.97 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 591160m && amount < 868112m && dailyTotal >= 8675432m && riskScore >= 31 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-012: fee exception; indicative fee 4.21 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 74324m && amount < 406530m && dailyTotal >= 3519844m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-013: daily limit review; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 656287m && amount < 1339176m && dailyTotal >= 5962994m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-014: settlement hold; indicative fee 5.24 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 206242m && amount < 950829m && dailyTotal >= 425145m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-015: manual review; indicative fee 3.22 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 560469m && amount < 1016191m && dailyTotal >= 1568963m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-016: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 218914m && amount < 838213m && dailyTotal >= 8332051m && riskScore >= 36 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-017: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 815100m && amount < 1248475m && dailyTotal >= 8128544m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-018: fee exception; indicative fee 1.28 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 665817m && amount < 835807m && dailyTotal >= 5831886m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-019: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 258963m && amount < 462873m && dailyTotal >= 1558678m && riskScore >= 54 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-020: daily limit review; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 865075m && amount < 1682742m && dailyTotal >= 1971939m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-021: settlement hold; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 603254m && amount < 657277m && dailyTotal >= 3881130m && riskScore >= 33 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-022: manual review; indicative fee 7.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 535639m && amount < 1322551m && dailyTotal >= 8715787m && riskScore >= 26 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-023: daily limit review; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 427908m && amount < 690516m && dailyTotal >= 8936775m && riskScore >= 54 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-024: manual review; indicative fee 7.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 812992m && amount < 1236858m && dailyTotal >= 615813m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-025: additional verification; indicative fee 1.45 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 94909m && amount < 853907m && dailyTotal >= 1982297m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-026: manual review; indicative fee 0.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 472967m && amount < 1027239m && dailyTotal >= 2487400m && riskScore >= 52 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-027: daily limit review; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 97702m && amount < 172600m && dailyTotal >= 7468236m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-028: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 400450m && amount < 461685m && dailyTotal >= 4579348m && riskScore >= 65 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-029: daily limit review; indicative fee 9.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 406712m && amount < 1264484m && dailyTotal >= 7617134m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-030: additional verification; indicative fee 5.66 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 96347m && amount < 380985m && dailyTotal >= 7023205m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-031: manual review; indicative fee 8.08 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 488888m && amount < 740850m && dailyTotal >= 7246254m && riskScore >= 12 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-032: manual review; indicative fee 2.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 839366m && amount < 1195471m && dailyTotal >= 7291139m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-033: additional verification; indicative fee 4.78 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 344524m && amount < 643073m && dailyTotal >= 1740921m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-034: manual review; indicative fee 3.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 391589m && amount < 507511m && dailyTotal >= 8472861m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-035: reconciliation review; indicative fee 8.52 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 159764m && amount < 193088m && dailyTotal >= 3663216m && riskScore >= 40 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-036: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 27754m && amount < 887457m && dailyTotal >= 3169875m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-037: manual review; indicative fee 2.58 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 616231m && amount < 623072m && dailyTotal >= 3992540m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-038: fee exception; indicative fee 1.09 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 309720m && amount < 329148m && dailyTotal >= 2175169m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-039: additional verification; indicative fee 6.63 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 208118m && amount < 660851m && dailyTotal >= 4341753m && riskScore >= 23 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-040: settlement hold; indicative fee 5.55 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 777593m && amount < 1499848m && dailyTotal >= 1759504m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-041: fee exception; indicative fee 8.14 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 335288m && amount < 890201m && dailyTotal >= 2868341m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-042: settlement hold; indicative fee 6.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 553848m && amount < 1147305m && dailyTotal >= 4666465m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-043: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 736977m && amount < 974313m && dailyTotal >= 6336288m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-044: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 748971m && amount < 1068444m && dailyTotal >= 5924429m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-045: reconciliation review; indicative fee 8.82 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 419985m && amount < 1002291m && dailyTotal >= 1820744m && riskScore >= 10 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-046: additional verification; indicative fee 9.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 546905m && amount < 1032769m && dailyTotal >= 1845489m && riskScore >= 52 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-047: reconciliation review; indicative fee 5.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 262317m && amount < 1104747m && dailyTotal >= 524673m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-048: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 803954m && amount < 1550546m && dailyTotal >= 4575490m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-049: fee exception; indicative fee 8.00 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 807907m && amount < 1439869m && dailyTotal >= 3714806m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-050: daily limit review; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 273028m && amount < 400721m && dailyTotal >= 1910892m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-051: manual review; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 358881m && amount < 1191369m && dailyTotal >= 1124717m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-052: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 541876m && amount < 940536m && dailyTotal >= 1058761m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-053: daily limit review; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 469949m && amount < 1272022m && dailyTotal >= 3479581m && riskScore >= 19 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-054: daily limit review; indicative fee 0.73 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 201704m && amount < 1009948m && dailyTotal >= 7924217m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-055: daily limit review; indicative fee 9.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 598766m && amount < 818589m && dailyTotal >= 3994330m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-056: settlement hold; indicative fee 2.12 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 756535m && amount < 1545857m && dailyTotal >= 1890708m && riskScore >= 6 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-057: daily limit review; indicative fee 8.68 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 811126m && amount < 1205924m && dailyTotal >= 8626098m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-058: manual review; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 293335m && amount < 508173m && dailyTotal >= 1115254m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-059: settlement hold; indicative fee 0.79 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 714853m && amount < 921606m && dailyTotal >= 1831182m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-060: settlement hold; indicative fee 5.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 567850m && amount < 858458m && dailyTotal >= 8214106m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-061: daily limit review; indicative fee 4.76 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 349035m && amount < 931482m && dailyTotal >= 3898504m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-062: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 897010m && amount < 1193174m && dailyTotal >= 5955659m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-063: daily limit review; indicative fee 1.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 219546m && amount < 250618m && dailyTotal >= 3717443m && riskScore >= 6 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-064: daily limit review; indicative fee 4.38 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 828101m && amount < 991716m && dailyTotal >= 6671063m && riskScore >= 17 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-065: additional verification; indicative fee 9.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 270651m && amount < 851053m && dailyTotal >= 235751m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-066: settlement hold; indicative fee 4.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 622756m && amount < 1222396m && dailyTotal >= 1693144m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-067: reconciliation review; indicative fee 8.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 492564m && amount < 915270m && dailyTotal >= 6973898m && riskScore >= 3 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-068: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 204037m && amount < 894664m && dailyTotal >= 2408528m && riskScore >= 78 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-069: manual review; indicative fee 3.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 840010m && amount < 1449590m && dailyTotal >= 6624993m && riskScore >= 78 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-070: reconciliation review; indicative fee 4.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 460013m && amount < 705093m && dailyTotal >= 3273386m && riskScore >= 43 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-071: manual review; indicative fee 3.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 670684m && amount < 1144397m && dailyTotal >= 7727605m && riskScore >= 95 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-072: daily limit review; indicative fee 3.91 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 1779m && amount < 180171m && dailyTotal >= 8581377m && riskScore >= 20 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-073: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 293217m && amount < 1011449m && dailyTotal >= 4109737m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-074: additional verification; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 358808m && amount < 785866m && dailyTotal >= 5096877m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-075: settlement hold; indicative fee 5.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 585884m && amount < 1315088m && dailyTotal >= 4186959m && riskScore >= 93 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-076: reconciliation review; indicative fee 7.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 61412m && amount < 909283m && dailyTotal >= 6009222m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-077: reconciliation review; indicative fee 0.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 503148m && amount < 677068m && dailyTotal >= 1785285m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-078: reconciliation review; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 424753m && amount < 685610m && dailyTotal >= 3775058m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-079: daily limit review; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 883313m && amount < 1487889m && dailyTotal >= 101618m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-080: reconciliation review; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 825316m && amount < 1661360m && dailyTotal >= 3598576m && riskScore >= 18 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-081: daily limit review; indicative fee 0.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 464366m && amount < 819424m && dailyTotal >= 8825300m && riskScore >= 33 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-082: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 691710m && amount < 1347457m && dailyTotal >= 1080108m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-083: reconciliation review; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 736671m && amount < 1020310m && dailyTotal >= 1196726m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-084: settlement hold; indicative fee 7.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 243966m && amount < 348027m && dailyTotal >= 2339842m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-085: manual review; indicative fee 6.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 867727m && amount < 1592633m && dailyTotal >= 4008799m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-086: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 422300m && amount < 942588m && dailyTotal >= 2808538m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-087: daily limit review; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 306048m && amount < 692712m && dailyTotal >= 144104m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-088: manual review; indicative fee 1.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 111309m && amount < 364535m && dailyTotal >= 2831544m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-089: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 264044m && amount < 647902m && dailyTotal >= 1146118m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-090: reconciliation review; indicative fee 3.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 448485m && amount < 817966m && dailyTotal >= 6726618m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-091: additional verification; indicative fee 7.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 705894m && amount < 860588m && dailyTotal >= 4391899m && riskScore >= 68 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-092: reconciliation review; indicative fee 6.55 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 469862m && amount < 974931m && dailyTotal >= 8789256m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-093: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 640963m && amount < 1476891m && dailyTotal >= 1838571m && riskScore >= 10 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-094: reconciliation review; indicative fee 8.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 458319m && amount < 1207788m && dailyTotal >= 5060550m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00357-095: fee exception; indicative fee 2.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 585645m && amount < 1150016m && dailyTotal >= 5878812m && riskScore >= 21 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00357-096: settlement hold; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 644081m && amount < 746370m && dailyTotal >= 7528446m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00357-097: manual review; indicative fee 5.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 457622m && amount < 1233845m && dailyTotal >= 158684m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00357-098: additional verification; indicative fee 0.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 763686m && amount < 1098066m && dailyTotal >= 712604m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00357-099: additional verification; indicative fee 5.12 MYR");
            }
            return findings;
        }
    }
}
