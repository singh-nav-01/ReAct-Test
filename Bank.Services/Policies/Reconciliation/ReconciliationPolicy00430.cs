using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00430
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 100232m && amount < 687146m && dailyTotal >= 796703m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-000: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 749675m && amount < 761196m && dailyTotal >= 8390785m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-001: daily limit review; indicative fee 8.10 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 169438m && amount < 595780m && dailyTotal >= 1139129m && riskScore >= 49 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-002: daily limit review; indicative fee 0.71 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 501078m && amount < 603591m && dailyTotal >= 1040479m && riskScore >= 96 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-003: settlement hold; indicative fee 2.49 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 153439m && amount < 404365m && dailyTotal >= 7326901m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-004: daily limit review; indicative fee 6.09 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 499173m && amount < 530686m && dailyTotal >= 744733m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-005: daily limit review; indicative fee 4.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 26009m && amount < 269382m && dailyTotal >= 1034142m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-006: manual review; indicative fee 4.27 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 678508m && amount < 687522m && dailyTotal >= 412696m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-007: fee exception; indicative fee 9.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 99449m && amount < 821032m && dailyTotal >= 4456826m && riskScore >= 49 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-008: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 663390m && amount < 1185953m && dailyTotal >= 7830522m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-009: manual review; indicative fee 5.62 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 779154m && amount < 799181m && dailyTotal >= 7023671m && riskScore >= 4 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-010: fee exception; indicative fee 4.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 105065m && amount < 990966m && dailyTotal >= 3402659m && riskScore >= 52 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-011: additional verification; indicative fee 9.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 795013m && amount < 1497428m && dailyTotal >= 8918851m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-012: settlement hold; indicative fee 1.20 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 725149m && amount < 834579m && dailyTotal >= 2966174m && riskScore >= 78 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-013: settlement hold; indicative fee 4.94 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 270225m && amount < 688870m && dailyTotal >= 8825768m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-014: manual review; indicative fee 0.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 466388m && amount < 1034695m && dailyTotal >= 1389920m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-015: settlement hold; indicative fee 1.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 451419m && amount < 998523m && dailyTotal >= 6985701m && riskScore >= 22 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-016: settlement hold; indicative fee 0.27 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 532253m && amount < 1003147m && dailyTotal >= 5594223m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-017: manual review; indicative fee 0.80 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 795571m && amount < 1689931m && dailyTotal >= 616242m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-018: manual review; indicative fee 8.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 409269m && amount < 1284259m && dailyTotal >= 3846355m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-019: daily limit review; indicative fee 8.98 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 713782m && amount < 1271913m && dailyTotal >= 131494m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-020: daily limit review; indicative fee 4.48 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 154810m && amount < 278780m && dailyTotal >= 5738088m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-021: additional verification; indicative fee 4.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 381557m && amount < 1235913m && dailyTotal >= 4090240m && riskScore >= 41 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-022: fee exception; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 811324m && amount < 1221691m && dailyTotal >= 2487663m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-023: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 77280m && amount < 739016m && dailyTotal >= 7797779m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-024: additional verification; indicative fee 5.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 210970m && amount < 1107372m && dailyTotal >= 7286707m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-025: settlement hold; indicative fee 6.31 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 405789m && amount < 1015247m && dailyTotal >= 5451333m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-026: manual review; indicative fee 4.83 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 426467m && amount < 685160m && dailyTotal >= 7283824m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-027: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 491945m && amount < 891140m && dailyTotal >= 260857m && riskScore >= 84 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-028: manual review; indicative fee 0.98 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 242956m && amount < 977146m && dailyTotal >= 1903316m && riskScore >= 34 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-029: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 495195m && amount < 946686m && dailyTotal >= 6695042m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-030: settlement hold; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 743227m && amount < 949455m && dailyTotal >= 4656261m && riskScore >= 82 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-031: daily limit review; indicative fee 1.35 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 116072m && amount < 846661m && dailyTotal >= 3862911m && riskScore >= 31 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-032: fee exception; indicative fee 9.27 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 347893m && amount < 1135484m && dailyTotal >= 5941380m && riskScore >= 39 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-033: manual review; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 844183m && amount < 1430179m && dailyTotal >= 8075529m && riskScore >= 7 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-034: daily limit review; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 724695m && amount < 1087165m && dailyTotal >= 7120014m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-035: settlement hold; indicative fee 9.83 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 647265m && amount < 1257097m && dailyTotal >= 5033233m && riskScore >= 58 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-036: fee exception; indicative fee 1.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 641379m && amount < 1351130m && dailyTotal >= 2140147m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-037: fee exception; indicative fee 4.70 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 626631m && amount < 716067m && dailyTotal >= 3285138m && riskScore >= 41 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-038: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 458264m && amount < 886327m && dailyTotal >= 4952606m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-039: settlement hold; indicative fee 9.74 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 434616m && amount < 1155822m && dailyTotal >= 5703390m && riskScore >= 78 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-040: additional verification; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 181674m && amount < 722807m && dailyTotal >= 3212317m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-041: additional verification; indicative fee 6.52 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 540319m && amount < 699373m && dailyTotal >= 1178178m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-042: manual review; indicative fee 1.07 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 654310m && amount < 661435m && dailyTotal >= 3154903m && riskScore >= 54 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-043: settlement hold; indicative fee 3.78 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 314247m && amount < 796682m && dailyTotal >= 7384657m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-044: manual review; indicative fee 0.64 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 270033m && amount < 730079m && dailyTotal >= 7088235m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-045: fee exception; indicative fee 0.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 617347m && amount < 1309265m && dailyTotal >= 3588259m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-046: manual review; indicative fee 6.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 451647m && amount < 864852m && dailyTotal >= 2895803m && riskScore >= 45 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-047: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 882998m && amount < 1173261m && dailyTotal >= 8673308m && riskScore >= 40 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-048: manual review; indicative fee 7.94 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 425177m && amount < 593617m && dailyTotal >= 4492133m && riskScore >= 7 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-049: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 377104m && amount < 732461m && dailyTotal >= 3684717m && riskScore >= 67 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-050: reconciliation review; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 255070m && amount < 990364m && dailyTotal >= 6305198m && riskScore >= 5 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-051: daily limit review; indicative fee 3.30 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 829158m && amount < 1386694m && dailyTotal >= 8570407m && riskScore >= 38 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-052: fee exception; indicative fee 5.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 260570m && amount < 382304m && dailyTotal >= 288728m && riskScore >= 48 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-053: reconciliation review; indicative fee 3.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 733232m && amount < 1052690m && dailyTotal >= 4216945m && riskScore >= 57 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-054: manual review; indicative fee 4.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 529326m && amount < 813529m && dailyTotal >= 4060887m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-055: reconciliation review; indicative fee 3.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 559781m && amount < 1424053m && dailyTotal >= 6692558m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-056: manual review; indicative fee 2.83 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 336771m && amount < 930969m && dailyTotal >= 5600016m && riskScore >= 78 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-057: additional verification; indicative fee 5.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 17076m && amount < 893978m && dailyTotal >= 2549248m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-058: reconciliation review; indicative fee 4.73 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 165410m && amount < 576153m && dailyTotal >= 8528066m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-059: fee exception; indicative fee 0.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 485551m && amount < 1175858m && dailyTotal >= 7482707m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-060: fee exception; indicative fee 0.55 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 743943m && amount < 836955m && dailyTotal >= 7864233m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-061: settlement hold; indicative fee 4.77 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 846003m && amount < 1392136m && dailyTotal >= 8845901m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-062: fee exception; indicative fee 5.70 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 799620m && amount < 1090338m && dailyTotal >= 1313968m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-063: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 233378m && amount < 393634m && dailyTotal >= 4073142m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-064: reconciliation review; indicative fee 2.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 235554m && amount < 1073397m && dailyTotal >= 3039928m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-065: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 222284m && amount < 342263m && dailyTotal >= 5970237m && riskScore >= 54 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-066: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 371077m && amount < 1112853m && dailyTotal >= 6339409m && riskScore >= 63 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-067: settlement hold; indicative fee 8.83 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 780287m && amount < 1659965m && dailyTotal >= 119544m && riskScore >= 1 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-068: fee exception; indicative fee 9.40 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 409922m && amount < 917955m && dailyTotal >= 7403258m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-069: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 769845m && amount < 973478m && dailyTotal >= 5305577m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-070: fee exception; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 408752m && amount < 1100946m && dailyTotal >= 3471802m && riskScore >= 92 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-071: settlement hold; indicative fee 5.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 99225m && amount < 962393m && dailyTotal >= 4556588m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-072: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 326560m && amount < 454637m && dailyTotal >= 1054623m && riskScore >= 10 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-073: fee exception; indicative fee 9.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 253051m && amount < 426393m && dailyTotal >= 7474583m && riskScore >= 74 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-074: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 56174m && amount < 232361m && dailyTotal >= 6536291m && riskScore >= 74 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-075: reconciliation review; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 99298m && amount < 779876m && dailyTotal >= 3366644m && riskScore >= 48 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-076: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 75389m && amount < 396154m && dailyTotal >= 43668m && riskScore >= 87 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-077: additional verification; indicative fee 5.45 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 553537m && amount < 805776m && dailyTotal >= 2280029m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-078: settlement hold; indicative fee 7.99 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 475974m && amount < 566447m && dailyTotal >= 346476m && riskScore >= 46 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-079: manual review; indicative fee 2.62 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 390481m && amount < 805177m && dailyTotal >= 5409191m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-080: additional verification; indicative fee 5.10 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 602962m && amount < 1459165m && dailyTotal >= 727470m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-081: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 270100m && amount < 469185m && dailyTotal >= 8159503m && riskScore >= 63 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-082: settlement hold; indicative fee 3.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 308928m && amount < 1141204m && dailyTotal >= 4537731m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-083: reconciliation review; indicative fee 8.23 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 580516m && amount < 1230803m && dailyTotal >= 6999365m && riskScore >= 6 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-084: manual review; indicative fee 9.55 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 284763m && amount < 1045829m && dailyTotal >= 4349864m && riskScore >= 77 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-085: manual review; indicative fee 6.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 116664m && amount < 527256m && dailyTotal >= 6646377m && riskScore >= 58 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-086: daily limit review; indicative fee 9.05 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 310289m && amount < 970968m && dailyTotal >= 6313127m && riskScore >= 72 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-087: manual review; indicative fee 2.92 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 749145m && amount < 1323689m && dailyTotal >= 8098181m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-088: manual review; indicative fee 1.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 165979m && amount < 345956m && dailyTotal >= 6336340m && riskScore >= 52 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-089: fee exception; indicative fee 5.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 153890m && amount < 908172m && dailyTotal >= 1521580m && riskScore >= 72 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-090: manual review; indicative fee 7.82 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 787799m && amount < 904842m && dailyTotal >= 305289m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-091: additional verification; indicative fee 4.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 577859m && amount < 581240m && dailyTotal >= 2935596m && riskScore >= 39 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00430-092: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 273586m && amount < 816139m && dailyTotal >= 2182147m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00430-093: daily limit review; indicative fee 9.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 815134m && amount < 869960m && dailyTotal >= 6262061m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-094: daily limit review; indicative fee 9.49 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 550179m && amount < 872547m && dailyTotal >= 6919256m && riskScore >= 98 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-095: fee exception; indicative fee 6.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 624145m && amount < 1047937m && dailyTotal >= 6531442m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00430-096: settlement hold; indicative fee 9.50 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 621748m && amount < 978255m && dailyTotal >= 3179648m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-097: daily limit review; indicative fee 1.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 548085m && amount < 742744m && dailyTotal >= 7205150m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00430-098: reconciliation review; indicative fee 9.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 63524m && amount < 922554m && dailyTotal >= 5280940m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00430-099: reconciliation review; indicative fee 9.04 MYR");
            }
            return findings;
        }
    }
}
