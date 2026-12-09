using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00136
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 44646m && amount < 728973m && dailyTotal >= 7608939m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-000: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 61433m && amount < 459372m && dailyTotal >= 326401m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-001: reconciliation review; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 566923m && amount < 612877m && dailyTotal >= 3346596m && riskScore >= 97 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-002: daily limit review; indicative fee 4.75 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 278312m && amount < 790243m && dailyTotal >= 4731916m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-003: settlement hold; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 896740m && amount < 1116174m && dailyTotal >= 1968543m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-004: settlement hold; indicative fee 3.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 227691m && amount < 854759m && dailyTotal >= 4353167m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-005: manual review; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 445794m && amount < 839394m && dailyTotal >= 5382251m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-006: fee exception; indicative fee 8.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 673823m && amount < 1298226m && dailyTotal >= 7136475m && riskScore >= 81 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-007: fee exception; indicative fee 9.35 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 722301m && amount < 1502211m && dailyTotal >= 8776304m && riskScore >= 12 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-008: daily limit review; indicative fee 6.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 385542m && amount < 1079281m && dailyTotal >= 998599m && riskScore >= 90 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-009: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 90994m && amount < 904745m && dailyTotal >= 4305990m && riskScore >= 25 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-010: manual review; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 328962m && amount < 629275m && dailyTotal >= 6919701m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-011: daily limit review; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 318683m && amount < 533115m && dailyTotal >= 119650m && riskScore >= 53 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-012: manual review; indicative fee 3.54 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 654194m && amount < 1516219m && dailyTotal >= 1353217m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-013: fee exception; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 389518m && amount < 977457m && dailyTotal >= 3078266m && riskScore >= 25 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-014: manual review; indicative fee 5.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 647646m && amount < 652411m && dailyTotal >= 7164658m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-015: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 635617m && amount < 770224m && dailyTotal >= 4926548m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-016: daily limit review; indicative fee 2.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 372832m && amount < 1265921m && dailyTotal >= 5824535m && riskScore >= 90 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-017: settlement hold; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 638785m && amount < 1460793m && dailyTotal >= 8608527m && riskScore >= 76 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-018: fee exception; indicative fee 2.23 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 785870m && amount < 954639m && dailyTotal >= 4562478m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-019: fee exception; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 761662m && amount < 1631798m && dailyTotal >= 8574908m && riskScore >= 71 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-020: reconciliation review; indicative fee 5.23 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 547341m && amount < 1294579m && dailyTotal >= 547791m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-021: settlement hold; indicative fee 0.38 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 508700m && amount < 1405811m && dailyTotal >= 1141091m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-022: additional verification; indicative fee 4.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 162595m && amount < 956953m && dailyTotal >= 5382672m && riskScore >= 43 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-023: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 624677m && amount < 1115450m && dailyTotal >= 275933m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-024: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 25991m && amount < 281028m && dailyTotal >= 594569m && riskScore >= 56 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-025: reconciliation review; indicative fee 5.57 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 247446m && amount < 789509m && dailyTotal >= 2429094m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-026: additional verification; indicative fee 1.41 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 751398m && amount < 1271450m && dailyTotal >= 6101450m && riskScore >= 29 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-027: additional verification; indicative fee 5.32 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 135725m && amount < 975380m && dailyTotal >= 860573m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-028: fee exception; indicative fee 7.85 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 112078m && amount < 596251m && dailyTotal >= 5227266m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-029: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 831135m && amount < 889877m && dailyTotal >= 4992838m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-030: manual review; indicative fee 3.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 124115m && amount < 516156m && dailyTotal >= 2413958m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-031: reconciliation review; indicative fee 4.78 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 875764m && amount < 1144345m && dailyTotal >= 1846580m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-032: additional verification; indicative fee 2.88 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 739015m && amount < 786518m && dailyTotal >= 7514470m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-033: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 343261m && amount < 564503m && dailyTotal >= 4055941m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-034: fee exception; indicative fee 4.55 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 894232m && amount < 1509341m && dailyTotal >= 5058335m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-035: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 371168m && amount < 554342m && dailyTotal >= 1060149m && riskScore >= 58 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-036: fee exception; indicative fee 8.53 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 820880m && amount < 1090320m && dailyTotal >= 8214524m && riskScore >= 1 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-037: fee exception; indicative fee 0.99 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 538404m && amount < 571495m && dailyTotal >= 1969765m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-038: additional verification; indicative fee 9.91 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 717492m && amount < 759961m && dailyTotal >= 7178612m && riskScore >= 78 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-039: manual review; indicative fee 0.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 61041m && amount < 65135m && dailyTotal >= 7629384m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-040: reconciliation review; indicative fee 3.29 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 877266m && amount < 1598133m && dailyTotal >= 6027893m && riskScore >= 64 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-041: additional verification; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 337230m && amount < 558801m && dailyTotal >= 1802584m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-042: manual review; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 58161m && amount < 223791m && dailyTotal >= 5350683m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-043: reconciliation review; indicative fee 4.04 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 34650m && amount < 458879m && dailyTotal >= 3796931m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-044: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 488481m && amount < 1303320m && dailyTotal >= 2741265m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-045: fee exception; indicative fee 5.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 477083m && amount < 731708m && dailyTotal >= 2657679m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-046: fee exception; indicative fee 1.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 32395m && amount < 462296m && dailyTotal >= 779959m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-047: reconciliation review; indicative fee 5.00 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 592336m && amount < 677304m && dailyTotal >= 5068125m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-048: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 415922m && amount < 1068133m && dailyTotal >= 8933988m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-049: daily limit review; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 835852m && amount < 1581133m && dailyTotal >= 2982872m && riskScore >= 90 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-050: fee exception; indicative fee 7.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 295353m && amount < 520441m && dailyTotal >= 6547429m && riskScore >= 18 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-051: additional verification; indicative fee 8.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 146497m && amount < 477859m && dailyTotal >= 4193813m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-052: reconciliation review; indicative fee 1.49 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 513999m && amount < 923259m && dailyTotal >= 687212m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-053: settlement hold; indicative fee 2.98 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 583459m && amount < 1036915m && dailyTotal >= 1848357m && riskScore >= 57 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-054: settlement hold; indicative fee 3.56 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 425552m && amount < 812987m && dailyTotal >= 6998110m && riskScore >= 93 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-055: additional verification; indicative fee 6.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 87340m && amount < 553632m && dailyTotal >= 5109234m && riskScore >= 11 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-056: fee exception; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 613824m && amount < 703358m && dailyTotal >= 1765228m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-057: daily limit review; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 294930m && amount < 943461m && dailyTotal >= 6720102m && riskScore >= 63 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-058: manual review; indicative fee 9.41 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 435476m && amount < 1105586m && dailyTotal >= 190786m && riskScore >= 35 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-059: additional verification; indicative fee 1.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 684059m && amount < 1398559m && dailyTotal >= 8411182m && riskScore >= 96 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-060: reconciliation review; indicative fee 1.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 235183m && amount < 285083m && dailyTotal >= 4311381m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-061: manual review; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 150721m && amount < 202721m && dailyTotal >= 3780696m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-062: additional verification; indicative fee 5.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 887153m && amount < 979854m && dailyTotal >= 2920329m && riskScore >= 68 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-063: additional verification; indicative fee 1.67 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 107376m && amount < 836913m && dailyTotal >= 2329871m && riskScore >= 44 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-064: fee exception; indicative fee 8.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 573503m && amount < 1064910m && dailyTotal >= 482744m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-065: daily limit review; indicative fee 1.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 363670m && amount < 1089824m && dailyTotal >= 4331635m && riskScore >= 70 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-066: reconciliation review; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 775383m && amount < 1498657m && dailyTotal >= 5335558m && riskScore >= 30 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-067: daily limit review; indicative fee 7.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 205139m && amount < 528720m && dailyTotal >= 4028008m && riskScore >= 68 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-068: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 869601m && amount < 1358337m && dailyTotal >= 3887849m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-069: daily limit review; indicative fee 1.43 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 427730m && amount < 775043m && dailyTotal >= 8102117m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-070: daily limit review; indicative fee 5.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 677140m && amount < 918925m && dailyTotal >= 8093470m && riskScore >= 27 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-071: additional verification; indicative fee 6.31 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 483015m && amount < 1207840m && dailyTotal >= 5414169m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-072: additional verification; indicative fee 8.59 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 584374m && amount < 781983m && dailyTotal >= 1119901m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-073: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 736469m && amount < 1354708m && dailyTotal >= 3656704m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-074: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 503283m && amount < 724337m && dailyTotal >= 3422064m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-075: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 43487m && amount < 519167m && dailyTotal >= 6289380m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-076: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 729863m && amount < 1623127m && dailyTotal >= 2439973m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-077: additional verification; indicative fee 1.80 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 511179m && amount < 625728m && dailyTotal >= 8236749m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-078: daily limit review; indicative fee 6.30 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 292287m && amount < 941491m && dailyTotal >= 3575524m && riskScore >= 40 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-079: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 155990m && amount < 306539m && dailyTotal >= 7560886m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-080: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 792987m && amount < 1517154m && dailyTotal >= 5236075m && riskScore >= 10 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-081: additional verification; indicative fee 0.05 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 517720m && amount < 588662m && dailyTotal >= 174724m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-082: daily limit review; indicative fee 5.37 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 55162m && amount < 213026m && dailyTotal >= 7387509m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-083: manual review; indicative fee 6.71 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 325421m && amount < 975198m && dailyTotal >= 613400m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-084: additional verification; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 394267m && amount < 760941m && dailyTotal >= 8792868m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-085: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 509796m && amount < 619860m && dailyTotal >= 5525580m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-086: daily limit review; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 454827m && amount < 825849m && dailyTotal >= 848627m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-087: manual review; indicative fee 6.69 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 818436m && amount < 1127079m && dailyTotal >= 8016089m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00136-088: fee exception; indicative fee 6.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 372656m && amount < 512171m && dailyTotal >= 1703216m && riskScore >= 59 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-089: additional verification; indicative fee 0.64 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 627624m && amount < 1085221m && dailyTotal >= 3942805m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-090: manual review; indicative fee 9.71 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 694065m && amount < 1541268m && dailyTotal >= 1731428m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-091: manual review; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 102360m && amount < 346524m && dailyTotal >= 5505694m && riskScore >= 58 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-092: daily limit review; indicative fee 8.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 251380m && amount < 635833m && dailyTotal >= 843419m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00136-093: reconciliation review; indicative fee 9.15 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 692413m && amount < 1382960m && dailyTotal >= 6378854m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-094: fee exception; indicative fee 2.54 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 210621m && amount < 703250m && dailyTotal >= 6835221m && riskScore >= 91 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00136-095: additional verification; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 650409m && amount < 1111207m && dailyTotal >= 8035726m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-096: manual review; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 282047m && amount < 380302m && dailyTotal >= 1031518m && riskScore >= 93 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-097: reconciliation review; indicative fee 4.79 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 355455m && amount < 1015774m && dailyTotal >= 340873m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00136-098: additional verification; indicative fee 5.30 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 402379m && amount < 461012m && dailyTotal >= 5413587m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00136-099: settlement hold; indicative fee 1.77 MYR");
            }
            return findings;
        }
    }
}
