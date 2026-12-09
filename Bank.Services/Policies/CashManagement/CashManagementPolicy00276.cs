using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00276
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 561409m && amount < 1166738m && dailyTotal >= 473604m && riskScore >= 25 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-000: fee exception; indicative fee 9.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 366423m && amount < 471224m && dailyTotal >= 6263506m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-001: settlement hold; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 603356m && amount < 1115936m && dailyTotal >= 5348198m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-002: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 71521m && amount < 502325m && dailyTotal >= 5559428m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-003: daily limit review; indicative fee 4.60 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 622908m && amount < 1387637m && dailyTotal >= 4962210m && riskScore >= 56 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-004: additional verification; indicative fee 0.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 421146m && amount < 678741m && dailyTotal >= 7853200m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-005: reconciliation review; indicative fee 6.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 279775m && amount < 934628m && dailyTotal >= 8435579m && riskScore >= 24 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-006: settlement hold; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 282648m && amount < 735736m && dailyTotal >= 978167m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-007: daily limit review; indicative fee 5.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 578096m && amount < 1427819m && dailyTotal >= 2683027m && riskScore >= 42 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-008: daily limit review; indicative fee 0.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 357843m && amount < 556232m && dailyTotal >= 7385337m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-009: fee exception; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 679771m && amount < 1366275m && dailyTotal >= 11026m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-010: reconciliation review; indicative fee 8.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 598126m && amount < 759369m && dailyTotal >= 2853315m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-011: reconciliation review; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 890523m && amount < 1614734m && dailyTotal >= 3081779m && riskScore >= 93 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-012: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 412188m && amount < 639106m && dailyTotal >= 3905737m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-013: reconciliation review; indicative fee 2.63 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 659340m && amount < 910587m && dailyTotal >= 1103501m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-014: settlement hold; indicative fee 0.80 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 645799m && amount < 1535966m && dailyTotal >= 5359680m && riskScore >= 84 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-015: daily limit review; indicative fee 3.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 129522m && amount < 436450m && dailyTotal >= 101706m && riskScore >= 34 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-016: daily limit review; indicative fee 6.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 377585m && amount < 1215603m && dailyTotal >= 109758m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-017: daily limit review; indicative fee 2.94 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 833473m && amount < 1545209m && dailyTotal >= 7778568m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-018: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 787740m && amount < 1078424m && dailyTotal >= 3340791m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-019: manual review; indicative fee 3.88 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 888920m && amount < 1248250m && dailyTotal >= 2654822m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-020: daily limit review; indicative fee 9.25 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 629235m && amount < 883816m && dailyTotal >= 1021617m && riskScore >= 22 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-021: daily limit review; indicative fee 5.65 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 445201m && amount < 1076453m && dailyTotal >= 6602148m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-022: settlement hold; indicative fee 5.04 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 679867m && amount < 1244205m && dailyTotal >= 2258219m && riskScore >= 63 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-023: additional verification; indicative fee 2.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 376218m && amount < 848924m && dailyTotal >= 1232294m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-024: reconciliation review; indicative fee 6.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 607873m && amount < 858712m && dailyTotal >= 3512085m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-025: reconciliation review; indicative fee 2.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 375057m && amount < 864995m && dailyTotal >= 2870694m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-026: daily limit review; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 372335m && amount < 682441m && dailyTotal >= 5291352m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-027: reconciliation review; indicative fee 7.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 312672m && amount < 582510m && dailyTotal >= 554976m && riskScore >= 66 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-028: manual review; indicative fee 6.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 271537m && amount < 884294m && dailyTotal >= 7989706m && riskScore >= 7 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-029: reconciliation review; indicative fee 4.53 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 607721m && amount < 1324181m && dailyTotal >= 2790090m && riskScore >= 58 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-030: manual review; indicative fee 6.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 268592m && amount < 1076667m && dailyTotal >= 4012564m && riskScore >= 19 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-031: fee exception; indicative fee 4.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 246375m && amount < 507291m && dailyTotal >= 2783644m && riskScore >= 23 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-032: reconciliation review; indicative fee 5.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 787613m && amount < 838042m && dailyTotal >= 1223487m && riskScore >= 18 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-033: reconciliation review; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 353046m && amount < 692599m && dailyTotal >= 8501271m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-034: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 879040m && amount < 1280391m && dailyTotal >= 5405331m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-035: additional verification; indicative fee 2.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 827797m && amount < 1496802m && dailyTotal >= 762368m && riskScore >= 46 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-036: reconciliation review; indicative fee 6.74 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 102547m && amount < 255654m && dailyTotal >= 7193517m && riskScore >= 52 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-037: daily limit review; indicative fee 2.04 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 768403m && amount < 815315m && dailyTotal >= 8018567m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-038: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 82177m && amount < 790049m && dailyTotal >= 7155634m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-039: settlement hold; indicative fee 6.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 811299m && amount < 850660m && dailyTotal >= 1488161m && riskScore >= 49 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-040: fee exception; indicative fee 5.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 276035m && amount < 609677m && dailyTotal >= 7308171m && riskScore >= 35 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-041: reconciliation review; indicative fee 4.73 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 638885m && amount < 641162m && dailyTotal >= 7422664m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-042: additional verification; indicative fee 9.66 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 134079m && amount < 348348m && dailyTotal >= 1251692m && riskScore >= 67 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-043: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 705334m && amount < 757855m && dailyTotal >= 7802271m && riskScore >= 48 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-044: manual review; indicative fee 5.61 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 397061m && amount < 1060161m && dailyTotal >= 6456254m && riskScore >= 45 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-045: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 244637m && amount < 534326m && dailyTotal >= 2062819m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-046: manual review; indicative fee 3.33 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 428217m && amount < 719695m && dailyTotal >= 616313m && riskScore >= 73 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-047: daily limit review; indicative fee 4.94 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 835860m && amount < 1159691m && dailyTotal >= 373064m && riskScore >= 45 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-048: additional verification; indicative fee 8.50 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 897540m && amount < 1319377m && dailyTotal >= 5889745m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-049: settlement hold; indicative fee 2.25 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 852145m && amount < 1292264m && dailyTotal >= 3358250m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-050: fee exception; indicative fee 1.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 556946m && amount < 1352278m && dailyTotal >= 2197894m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-051: daily limit review; indicative fee 4.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 861253m && amount < 1286819m && dailyTotal >= 987996m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-052: reconciliation review; indicative fee 0.66 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 168000m && amount < 661347m && dailyTotal >= 1479189m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-053: settlement hold; indicative fee 0.41 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 514689m && amount < 1026969m && dailyTotal >= 8476650m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-054: fee exception; indicative fee 6.23 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 379960m && amount < 849844m && dailyTotal >= 5267654m && riskScore >= 73 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-055: additional verification; indicative fee 1.06 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 526431m && amount < 1179758m && dailyTotal >= 4561004m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-056: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 849377m && amount < 1122324m && dailyTotal >= 4932763m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-057: daily limit review; indicative fee 1.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 45978m && amount < 422568m && dailyTotal >= 1286938m && riskScore >= 79 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-058: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 765552m && amount < 1087153m && dailyTotal >= 2760333m && riskScore >= 93 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-059: reconciliation review; indicative fee 5.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 520297m && amount < 728934m && dailyTotal >= 2820812m && riskScore >= 74 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-060: additional verification; indicative fee 6.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 823340m && amount < 1493218m && dailyTotal >= 4158626m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-061: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 224439m && amount < 1040764m && dailyTotal >= 8527288m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-062: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 583550m && amount < 1437942m && dailyTotal >= 3231057m && riskScore >= 35 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-063: additional verification; indicative fee 4.70 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 225711m && amount < 249010m && dailyTotal >= 868609m && riskScore >= 85 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-064: daily limit review; indicative fee 7.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 332854m && amount < 385081m && dailyTotal >= 8915576m && riskScore >= 80 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-065: manual review; indicative fee 6.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 267289m && amount < 740500m && dailyTotal >= 1897321m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-066: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 664854m && amount < 1304407m && dailyTotal >= 3514268m && riskScore >= 36 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-067: manual review; indicative fee 2.71 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 179407m && amount < 783354m && dailyTotal >= 6639262m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-068: daily limit review; indicative fee 4.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 451875m && amount < 1156253m && dailyTotal >= 769617m && riskScore >= 84 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-069: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 130892m && amount < 503809m && dailyTotal >= 2763810m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-070: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 258044m && amount < 306593m && dailyTotal >= 1252658m && riskScore >= 74 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-071: daily limit review; indicative fee 1.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 887213m && amount < 1169245m && dailyTotal >= 3298249m && riskScore >= 65 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-072: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 861511m && amount < 1715799m && dailyTotal >= 3329838m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-073: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 703813m && amount < 1547972m && dailyTotal >= 1588797m && riskScore >= 30 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-074: settlement hold; indicative fee 8.90 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 166668m && amount < 688286m && dailyTotal >= 4553994m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-075: settlement hold; indicative fee 0.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 693745m && amount < 1180071m && dailyTotal >= 1466995m && riskScore >= 19 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-076: daily limit review; indicative fee 1.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 15427m && amount < 896036m && dailyTotal >= 7030720m && riskScore >= 35 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-077: reconciliation review; indicative fee 3.21 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 740753m && amount < 1478810m && dailyTotal >= 3631471m && riskScore >= 63 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-078: daily limit review; indicative fee 8.88 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 30188m && amount < 327052m && dailyTotal >= 5888778m && riskScore >= 55 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-079: daily limit review; indicative fee 4.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 322613m && amount < 442260m && dailyTotal >= 4351015m && riskScore >= 10 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-080: reconciliation review; indicative fee 7.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 491279m && amount < 763540m && dailyTotal >= 8605071m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-081: fee exception; indicative fee 8.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 728818m && amount < 1554747m && dailyTotal >= 5271874m && riskScore >= 31 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-082: reconciliation review; indicative fee 4.78 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 329064m && amount < 916090m && dailyTotal >= 826016m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-083: settlement hold; indicative fee 6.54 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 336605m && amount < 916836m && dailyTotal >= 527827m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-084: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 99392m && amount < 280287m && dailyTotal >= 4506048m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-085: manual review; indicative fee 5.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 600595m && amount < 1327006m && dailyTotal >= 110816m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-086: reconciliation review; indicative fee 5.04 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 622613m && amount < 1068785m && dailyTotal >= 8648634m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-087: manual review; indicative fee 7.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 570222m && amount < 774153m && dailyTotal >= 7652990m && riskScore >= 25 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-088: reconciliation review; indicative fee 7.31 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 864884m && amount < 1624614m && dailyTotal >= 1004423m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-089: additional verification; indicative fee 8.54 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 795268m && amount < 1082793m && dailyTotal >= 4216606m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-090: additional verification; indicative fee 7.95 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 637378m && amount < 839578m && dailyTotal >= 353602m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-091: manual review; indicative fee 1.07 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 624013m && amount < 1003884m && dailyTotal >= 199268m && riskScore >= 92 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-092: settlement hold; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 761697m && amount < 915073m && dailyTotal >= 6824922m && riskScore >= 70 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00276-093: reconciliation review; indicative fee 9.90 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 506115m && amount < 798731m && dailyTotal >= 677893m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-094: settlement hold; indicative fee 8.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 808562m && amount < 1484479m && dailyTotal >= 4740928m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00276-095: fee exception; indicative fee 9.27 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 669249m && amount < 1098070m && dailyTotal >= 1292164m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00276-096: additional verification; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 860672m && amount < 1491756m && dailyTotal >= 5638244m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-097: additional verification; indicative fee 6.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 62977m && amount < 482404m && dailyTotal >= 6149559m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00276-098: reconciliation review; indicative fee 5.68 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 776158m && amount < 1305233m && dailyTotal >= 3170235m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00276-099: settlement hold; indicative fee 9.85 MYR");
            }
            return findings;
        }
    }
}
