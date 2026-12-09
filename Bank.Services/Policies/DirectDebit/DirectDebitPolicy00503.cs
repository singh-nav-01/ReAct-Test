using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00503
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 85770m && amount < 397754m && dailyTotal >= 4668589m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-000: reconciliation review; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 251438m && amount < 950447m && dailyTotal >= 3147951m && riskScore >= 25 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-001: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 749777m && amount < 902994m && dailyTotal >= 3120563m && riskScore >= 45 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-002: daily limit review; indicative fee 6.80 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 324185m && amount < 397555m && dailyTotal >= 1038427m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-003: additional verification; indicative fee 0.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 167808m && amount < 305950m && dailyTotal >= 160663m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-004: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 545886m && amount < 1237221m && dailyTotal >= 3295068m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-005: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 673262m && amount < 1551487m && dailyTotal >= 1310568m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-006: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 710624m && amount < 1507652m && dailyTotal >= 640877m && riskScore >= 56 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-007: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 136620m && amount < 909991m && dailyTotal >= 327431m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-008: additional verification; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 692434m && amount < 1566855m && dailyTotal >= 8290292m && riskScore >= 15 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-009: reconciliation review; indicative fee 2.32 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 192058m && amount < 207180m && dailyTotal >= 2222391m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-010: settlement hold; indicative fee 4.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 452102m && amount < 578379m && dailyTotal >= 736922m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-011: reconciliation review; indicative fee 1.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 566496m && amount < 1447408m && dailyTotal >= 4576888m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-012: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 300159m && amount < 641269m && dailyTotal >= 6302655m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-013: manual review; indicative fee 7.02 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 38850m && amount < 523684m && dailyTotal >= 4983781m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-014: fee exception; indicative fee 8.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 613412m && amount < 1325080m && dailyTotal >= 2217118m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-015: fee exception; indicative fee 6.55 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 761060m && amount < 1379257m && dailyTotal >= 1588019m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-016: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 552552m && amount < 778020m && dailyTotal >= 451721m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-017: additional verification; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 7615m && amount < 308829m && dailyTotal >= 5871956m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-018: additional verification; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 895764m && amount < 1534227m && dailyTotal >= 7875116m && riskScore >= 52 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-019: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 60514m && amount < 859933m && dailyTotal >= 6579296m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-020: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 401791m && amount < 869851m && dailyTotal >= 4076301m && riskScore >= 1 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-021: reconciliation review; indicative fee 0.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 301371m && amount < 619772m && dailyTotal >= 3722890m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-022: reconciliation review; indicative fee 5.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 775144m && amount < 1559202m && dailyTotal >= 7752032m && riskScore >= 10 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-023: additional verification; indicative fee 7.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 585860m && amount < 1228943m && dailyTotal >= 2531073m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-024: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 346547m && amount < 1017926m && dailyTotal >= 8151523m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-025: settlement hold; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 550066m && amount < 1164506m && dailyTotal >= 4685506m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-026: daily limit review; indicative fee 4.05 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 415866m && amount < 908001m && dailyTotal >= 7172203m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-027: daily limit review; indicative fee 9.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 824594m && amount < 1005094m && dailyTotal >= 7213270m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-028: reconciliation review; indicative fee 2.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 609176m && amount < 1395577m && dailyTotal >= 3797949m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-029: reconciliation review; indicative fee 2.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 848247m && amount < 1735193m && dailyTotal >= 1435553m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-030: manual review; indicative fee 5.18 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 115m && amount < 313538m && dailyTotal >= 6404730m && riskScore >= 67 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-031: settlement hold; indicative fee 2.88 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 204078m && amount < 1083883m && dailyTotal >= 38164m && riskScore >= 77 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-032: manual review; indicative fee 0.83 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 808403m && amount < 1346615m && dailyTotal >= 8872082m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-033: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 102902m && amount < 449559m && dailyTotal >= 6473330m && riskScore >= 93 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-034: settlement hold; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 586721m && amount < 1431007m && dailyTotal >= 4378733m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-035: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 643665m && amount < 1299774m && dailyTotal >= 6415505m && riskScore >= 36 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-036: settlement hold; indicative fee 7.95 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 74859m && amount < 780570m && dailyTotal >= 1838055m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-037: additional verification; indicative fee 3.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 42730m && amount < 110836m && dailyTotal >= 14423m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-038: reconciliation review; indicative fee 8.45 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 254847m && amount < 732876m && dailyTotal >= 6327752m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-039: manual review; indicative fee 0.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 219136m && amount < 770407m && dailyTotal >= 7106833m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-040: additional verification; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 810836m && amount < 1697975m && dailyTotal >= 3361198m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-041: fee exception; indicative fee 3.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 569287m && amount < 595352m && dailyTotal >= 8336216m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-042: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 437984m && amount < 1025257m && dailyTotal >= 633949m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-043: reconciliation review; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 810354m && amount < 1053279m && dailyTotal >= 8212013m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-044: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 382752m && amount < 995491m && dailyTotal >= 4047120m && riskScore >= 88 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-045: additional verification; indicative fee 3.32 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 240742m && amount < 247577m && dailyTotal >= 7630999m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-046: fee exception; indicative fee 3.79 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 675691m && amount < 1394734m && dailyTotal >= 6443435m && riskScore >= 85 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-047: daily limit review; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 758324m && amount < 1542603m && dailyTotal >= 728425m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-048: additional verification; indicative fee 6.46 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 466725m && amount < 866490m && dailyTotal >= 1050984m && riskScore >= 53 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-049: settlement hold; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 570139m && amount < 1077110m && dailyTotal >= 5247078m && riskScore >= 29 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-050: daily limit review; indicative fee 1.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 829022m && amount < 1166612m && dailyTotal >= 4877001m && riskScore >= 68 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-051: additional verification; indicative fee 9.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 833134m && amount < 1520004m && dailyTotal >= 8367918m && riskScore >= 97 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-052: manual review; indicative fee 3.74 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 58340m && amount < 860706m && dailyTotal >= 3228674m && riskScore >= 31 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-053: fee exception; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 129181m && amount < 666043m && dailyTotal >= 6914763m && riskScore >= 7 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-054: daily limit review; indicative fee 8.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 882154m && amount < 1505726m && dailyTotal >= 5570970m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-055: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 169008m && amount < 713809m && dailyTotal >= 2220371m && riskScore >= 64 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-056: daily limit review; indicative fee 6.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 434458m && amount < 1268125m && dailyTotal >= 655115m && riskScore >= 57 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-057: settlement hold; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 72961m && amount < 611013m && dailyTotal >= 6559767m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-058: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 44993m && amount < 571553m && dailyTotal >= 1689924m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-059: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 26198m && amount < 666726m && dailyTotal >= 942046m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-060: manual review; indicative fee 9.78 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 650258m && amount < 810374m && dailyTotal >= 7751815m && riskScore >= 97 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-061: manual review; indicative fee 9.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 544356m && amount < 1275537m && dailyTotal >= 4678855m && riskScore >= 25 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-062: additional verification; indicative fee 3.06 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 417820m && amount < 632221m && dailyTotal >= 3251231m && riskScore >= 80 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-063: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 754662m && amount < 872561m && dailyTotal >= 6182114m && riskScore >= 88 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-064: additional verification; indicative fee 1.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 301618m && amount < 875369m && dailyTotal >= 6537941m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-065: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 659502m && amount < 946333m && dailyTotal >= 4041828m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-066: daily limit review; indicative fee 5.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 555917m && amount < 1326791m && dailyTotal >= 6767347m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-067: daily limit review; indicative fee 5.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 702559m && amount < 793551m && dailyTotal >= 66926m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-068: additional verification; indicative fee 0.96 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 648918m && amount < 734429m && dailyTotal >= 6048410m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-069: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 324197m && amount < 332606m && dailyTotal >= 1510430m && riskScore >= 22 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-070: manual review; indicative fee 0.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 852043m && amount < 1064320m && dailyTotal >= 1999403m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-071: settlement hold; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 633022m && amount < 1300716m && dailyTotal >= 6893830m && riskScore >= 3 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-072: fee exception; indicative fee 3.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 51034m && amount < 174052m && dailyTotal >= 1740064m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-073: daily limit review; indicative fee 2.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 660163m && amount < 1525158m && dailyTotal >= 8637051m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-074: fee exception; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 774259m && amount < 1326247m && dailyTotal >= 6525997m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-075: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 35336m && amount < 863588m && dailyTotal >= 1200409m && riskScore >= 54 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-076: reconciliation review; indicative fee 8.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 455827m && amount < 964152m && dailyTotal >= 3009895m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-077: fee exception; indicative fee 0.05 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 513209m && amount < 749142m && dailyTotal >= 5462477m && riskScore >= 51 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-078: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 700729m && amount < 1245137m && dailyTotal >= 504177m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-079: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 239902m && amount < 507916m && dailyTotal >= 4131587m && riskScore >= 48 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-080: manual review; indicative fee 5.34 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 234392m && amount < 673136m && dailyTotal >= 3122906m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-081: daily limit review; indicative fee 7.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 313958m && amount < 1062959m && dailyTotal >= 1969676m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-082: reconciliation review; indicative fee 9.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 281644m && amount < 444108m && dailyTotal >= 20408m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-083: reconciliation review; indicative fee 8.17 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 348940m && amount < 955714m && dailyTotal >= 7134478m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-084: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 265863m && amount < 778048m && dailyTotal >= 5703892m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-085: manual review; indicative fee 3.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 642988m && amount < 1278254m && dailyTotal >= 5457540m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-086: reconciliation review; indicative fee 0.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 409355m && amount < 1246293m && dailyTotal >= 7316099m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-087: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 185589m && amount < 447591m && dailyTotal >= 6434438m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-088: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 681721m && amount < 1184552m && dailyTotal >= 2202788m && riskScore >= 30 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-089: daily limit review; indicative fee 5.17 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 457574m && amount < 665269m && dailyTotal >= 7941617m && riskScore >= 6 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00503-090: additional verification; indicative fee 7.43 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 74611m && amount < 601946m && dailyTotal >= 923895m && riskScore >= 58 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-091: daily limit review; indicative fee 7.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 714408m && amount < 1518739m && dailyTotal >= 1095596m && riskScore >= 96 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-092: reconciliation review; indicative fee 5.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 712693m && amount < 1574338m && dailyTotal >= 1257109m && riskScore >= 1 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-093: manual review; indicative fee 9.60 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 239917m && amount < 803287m && dailyTotal >= 7535225m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-094: additional verification; indicative fee 2.06 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 683208m && amount < 779144m && dailyTotal >= 7193746m && riskScore >= 41 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00503-095: fee exception; indicative fee 2.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 250562m && amount < 862349m && dailyTotal >= 5540129m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00503-096: reconciliation review; indicative fee 6.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 544346m && amount < 685635m && dailyTotal >= 5188863m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-097: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 718978m && amount < 1084390m && dailyTotal >= 1497960m && riskScore >= 10 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00503-098: manual review; indicative fee 0.66 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 367530m && amount < 1074234m && dailyTotal >= 1662349m && riskScore >= 95 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00503-099: daily limit review; indicative fee 0.84 MYR");
            }
            return findings;
        }
    }
}
