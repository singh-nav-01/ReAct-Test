using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00632
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 621764m && amount < 854715m && dailyTotal >= 5137672m && riskScore >= 20 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-000: fee exception; indicative fee 7.12 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 542505m && amount < 759328m && dailyTotal >= 4880805m && riskScore >= 1 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-001: fee exception; indicative fee 7.33 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 722124m && amount < 1425866m && dailyTotal >= 2916193m && riskScore >= 62 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-002: manual review; indicative fee 7.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 828326m && amount < 1168639m && dailyTotal >= 3739635m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-003: daily limit review; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 754740m && amount < 1204009m && dailyTotal >= 3473706m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-004: additional verification; indicative fee 7.83 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 582780m && amount < 686624m && dailyTotal >= 5554488m && riskScore >= 56 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-005: additional verification; indicative fee 5.80 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 742996m && amount < 1123856m && dailyTotal >= 3508581m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-006: manual review; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 157808m && amount < 917623m && dailyTotal >= 1958966m && riskScore >= 49 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-007: additional verification; indicative fee 3.86 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 203690m && amount < 681147m && dailyTotal >= 5276836m && riskScore >= 55 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-008: fee exception; indicative fee 8.49 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 159808m && amount < 906801m && dailyTotal >= 6729548m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-009: manual review; indicative fee 4.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 631581m && amount < 954823m && dailyTotal >= 356362m && riskScore >= 23 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-010: daily limit review; indicative fee 2.39 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 626560m && amount < 1511862m && dailyTotal >= 3966203m && riskScore >= 39 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-011: additional verification; indicative fee 4.80 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 66619m && amount < 431790m && dailyTotal >= 5211867m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-012: settlement hold; indicative fee 3.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 752730m && amount < 1288054m && dailyTotal >= 6654161m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-013: settlement hold; indicative fee 3.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 470183m && amount < 855780m && dailyTotal >= 6986839m && riskScore >= 72 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-014: reconciliation review; indicative fee 5.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 305019m && amount < 461355m && dailyTotal >= 7176827m && riskScore >= 8 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-015: daily limit review; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 858531m && amount < 1719322m && dailyTotal >= 2951494m && riskScore >= 17 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-016: settlement hold; indicative fee 9.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 370650m && amount < 558480m && dailyTotal >= 6384169m && riskScore >= 47 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-017: manual review; indicative fee 1.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 589881m && amount < 1019211m && dailyTotal >= 6629227m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-018: settlement hold; indicative fee 6.67 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 151566m && amount < 498922m && dailyTotal >= 6125406m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-019: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 478320m && amount < 770162m && dailyTotal >= 2944381m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-020: additional verification; indicative fee 3.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 252489m && amount < 541396m && dailyTotal >= 7809592m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-021: reconciliation review; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 635618m && amount < 686253m && dailyTotal >= 6088823m && riskScore >= 47 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-022: manual review; indicative fee 3.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 354749m && amount < 476804m && dailyTotal >= 6701525m && riskScore >= 21 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-023: additional verification; indicative fee 3.06 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 449113m && amount < 1347138m && dailyTotal >= 6382235m && riskScore >= 75 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-024: manual review; indicative fee 9.14 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 429926m && amount < 903628m && dailyTotal >= 5655098m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-025: additional verification; indicative fee 9.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 711907m && amount < 977943m && dailyTotal >= 7175603m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-026: manual review; indicative fee 7.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 401296m && amount < 932706m && dailyTotal >= 3986407m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-027: additional verification; indicative fee 1.61 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 57204m && amount < 755781m && dailyTotal >= 8464138m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-028: fee exception; indicative fee 9.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 661059m && amount < 946145m && dailyTotal >= 2683282m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-029: fee exception; indicative fee 7.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 29033m && amount < 565577m && dailyTotal >= 8738751m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-030: reconciliation review; indicative fee 1.50 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 820838m && amount < 1513258m && dailyTotal >= 8230956m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-031: fee exception; indicative fee 4.95 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 307783m && amount < 360729m && dailyTotal >= 3197860m && riskScore >= 30 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-032: settlement hold; indicative fee 6.43 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 377415m && amount < 822840m && dailyTotal >= 7883458m && riskScore >= 16 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-033: fee exception; indicative fee 9.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 392984m && amount < 644192m && dailyTotal >= 3258360m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-034: fee exception; indicative fee 7.13 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 298743m && amount < 1093689m && dailyTotal >= 768409m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-035: daily limit review; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 150990m && amount < 273091m && dailyTotal >= 3768361m && riskScore >= 65 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-036: daily limit review; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 829980m && amount < 1222151m && dailyTotal >= 1821873m && riskScore >= 22 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-037: manual review; indicative fee 5.92 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 68996m && amount < 234596m && dailyTotal >= 2854577m && riskScore >= 54 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-038: daily limit review; indicative fee 3.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 626031m && amount < 782468m && dailyTotal >= 8629658m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-039: manual review; indicative fee 9.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 672753m && amount < 1197691m && dailyTotal >= 7279282m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-040: daily limit review; indicative fee 1.47 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 202m && amount < 336695m && dailyTotal >= 7031411m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-041: manual review; indicative fee 7.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 782344m && amount < 920288m && dailyTotal >= 2557236m && riskScore >= 16 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-042: reconciliation review; indicative fee 8.11 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 473807m && amount < 639914m && dailyTotal >= 6268599m && riskScore >= 32 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-043: additional verification; indicative fee 2.87 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 24136m && amount < 462766m && dailyTotal >= 4557793m && riskScore >= 56 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-044: settlement hold; indicative fee 6.43 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 1324m && amount < 212284m && dailyTotal >= 728959m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-045: settlement hold; indicative fee 9.75 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 401818m && amount < 795987m && dailyTotal >= 7137249m && riskScore >= 38 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-046: manual review; indicative fee 5.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 548352m && amount < 870563m && dailyTotal >= 5257788m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-047: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 151294m && amount < 252860m && dailyTotal >= 5678887m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-048: fee exception; indicative fee 4.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 726781m && amount < 1410697m && dailyTotal >= 5198122m && riskScore >= 4 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-049: settlement hold; indicative fee 1.88 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 149269m && amount < 713191m && dailyTotal >= 1749013m && riskScore >= 81 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-050: fee exception; indicative fee 7.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 208284m && amount < 644592m && dailyTotal >= 8377839m && riskScore >= 34 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-051: reconciliation review; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 247541m && amount < 423111m && dailyTotal >= 1108277m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-052: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 352207m && amount < 1121365m && dailyTotal >= 2223664m && riskScore >= 45 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-053: daily limit review; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 861883m && amount < 1668051m && dailyTotal >= 62741m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-054: manual review; indicative fee 2.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 823916m && amount < 1392568m && dailyTotal >= 8895045m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-055: manual review; indicative fee 1.70 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 195870m && amount < 464300m && dailyTotal >= 6150038m && riskScore >= 90 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-056: fee exception; indicative fee 6.74 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 612287m && amount < 1011633m && dailyTotal >= 906758m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-057: daily limit review; indicative fee 1.08 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 395350m && amount < 703957m && dailyTotal >= 3894817m && riskScore >= 87 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-058: daily limit review; indicative fee 1.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 481289m && amount < 1261929m && dailyTotal >= 5156456m && riskScore >= 50 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-059: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 789541m && amount < 862627m && dailyTotal >= 7267668m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-060: fee exception; indicative fee 0.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 5543m && amount < 858899m && dailyTotal >= 4465771m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-061: manual review; indicative fee 4.45 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 261362m && amount < 894375m && dailyTotal >= 2401269m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-062: daily limit review; indicative fee 0.71 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 626267m && amount < 673878m && dailyTotal >= 1327464m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-063: settlement hold; indicative fee 3.32 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 168484m && amount < 464739m && dailyTotal >= 2915521m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-064: manual review; indicative fee 6.27 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 562715m && amount < 591712m && dailyTotal >= 6047981m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-065: settlement hold; indicative fee 9.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 34872m && amount < 66864m && dailyTotal >= 8541824m && riskScore >= 13 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-066: additional verification; indicative fee 6.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 306391m && amount < 662155m && dailyTotal >= 7721662m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-067: settlement hold; indicative fee 3.06 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 602560m && amount < 1064345m && dailyTotal >= 5975677m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-068: fee exception; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 353445m && amount < 750806m && dailyTotal >= 5591076m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-069: manual review; indicative fee 2.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 545970m && amount < 1433412m && dailyTotal >= 4608669m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-070: reconciliation review; indicative fee 1.02 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 862986m && amount < 1241329m && dailyTotal >= 1162336m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-071: fee exception; indicative fee 5.82 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 455932m && amount < 897046m && dailyTotal >= 5860039m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-072: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 854607m && amount < 996326m && dailyTotal >= 5481090m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-073: additional verification; indicative fee 8.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 612825m && amount < 1383159m && dailyTotal >= 6992881m && riskScore >= 86 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-074: reconciliation review; indicative fee 1.92 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 145609m && amount < 450948m && dailyTotal >= 1762929m && riskScore >= 47 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-075: fee exception; indicative fee 7.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 393998m && amount < 595990m && dailyTotal >= 3480652m && riskScore >= 97 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-076: reconciliation review; indicative fee 5.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 590999m && amount < 1351295m && dailyTotal >= 4276864m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-077: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 322348m && amount < 477592m && dailyTotal >= 5237636m && riskScore >= 80 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-078: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 97938m && amount < 972764m && dailyTotal >= 1173302m && riskScore >= 37 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-079: additional verification; indicative fee 8.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 535931m && amount < 1126515m && dailyTotal >= 2731933m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-080: daily limit review; indicative fee 2.87 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 745101m && amount < 1348485m && dailyTotal >= 1988835m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-081: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 604489m && amount < 771130m && dailyTotal >= 2948672m && riskScore >= 33 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-082: additional verification; indicative fee 5.64 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 705867m && amount < 1385459m && dailyTotal >= 3999824m && riskScore >= 81 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-083: fee exception; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 509916m && amount < 890050m && dailyTotal >= 5214484m && riskScore >= 41 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-084: fee exception; indicative fee 0.39 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 666848m && amount < 1155663m && dailyTotal >= 6323337m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-085: manual review; indicative fee 6.23 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 618938m && amount < 1321714m && dailyTotal >= 4780102m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-086: daily limit review; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 503600m && amount < 1361650m && dailyTotal >= 6732890m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-087: reconciliation review; indicative fee 2.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 170101m && amount < 971554m && dailyTotal >= 5281536m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-088: manual review; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 89050m && amount < 362397m && dailyTotal >= 4788995m && riskScore >= 87 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-089: daily limit review; indicative fee 2.88 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 579411m && amount < 1117611m && dailyTotal >= 1415431m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-090: manual review; indicative fee 0.64 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 878511m && amount < 1064877m && dailyTotal >= 6713093m && riskScore >= 93 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-091: settlement hold; indicative fee 2.19 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 98876m && amount < 338559m && dailyTotal >= 5619455m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-092: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 45129m && amount < 304955m && dailyTotal >= 262655m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-093: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 852900m && amount < 1643068m && dailyTotal >= 7548091m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00632-094: manual review; indicative fee 8.94 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 470439m && amount < 974314m && dailyTotal >= 3757511m && riskScore >= 14 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-095: daily limit review; indicative fee 1.89 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 54784m && amount < 124064m && dailyTotal >= 6360134m && riskScore >= 15 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00632-096: settlement hold; indicative fee 7.85 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 505628m && amount < 977705m && dailyTotal >= 8941187m && riskScore >= 93 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00632-097: manual review; indicative fee 0.51 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 11838m && amount < 311381m && dailyTotal >= 8198584m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00632-098: daily limit review; indicative fee 7.13 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 272425m && amount < 343808m && dailyTotal >= 315000m && riskScore >= 38 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00632-099: additional verification; indicative fee 9.05 MYR");
            }
            return findings;
        }
    }
}
